"""Read-only checks for saved, directly serialized Cave of Gold objects."""
import re
import sys
from collections import Counter
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[3]
ASSETS = REPO_ROOT / "AI_Driven_CaveOfGold" / "Assets"


def scan(text, *, kroskow=False):
    scripts = {}
    for meta in (ASSETS / "_Game/Scripts").rglob("*.cs.meta"):
        guid = re.search(r"^guid: (\w+)", meta.read_text(encoding="utf-8-sig"), re.M)
        if guid:
            scripts[guid[1]] = meta.name[:-8]
    blocks = re.split(r"^--- !u!\d+ &(-?\d+).*\n", text, flags=re.M)
    objects = dict(zip(blocks[1::2], blocks[2::2]))
    kinds = {}
    issues = []
    for key, body in objects.items():
        match = re.search(r"  m_Script: .*guid: (\w+)", body)
        kinds[key] = scripts.get(match[1], "External") if match else body.split(":")[0]
        if "  m_Script: {fileID: 0}" in body:
            issues.append(f"{key}: missing script")
    if "PrefabInstance" in kinds.values():
        issues.append("Inspect prefab instances in Unity before interpreting missing links")

    def link(body, field):
        match = re.search(r"^  " + field + r": \{fileID: (-?\d+)\}", body, re.M)
        return match[1] if match else "0"

    def list_links(body, field):
        items = re.search(r"^  " + field + r":\n((?:  - \{fileID: -?\d+\}\n)+)", body, re.M)
        return re.findall(r"fileID: (-?\d+)", items[1]) if items else []

    counts = Counter(kinds.values())
    players = {link(objects[k], "m_GameObject") for k, v in kinds.items()
               if v in ("PlayerMovement", "HookSwing", "TokenHealth", "PlayerWeapons")}
    if len(players) != 1 or not players <= objects.keys():
        issues.append("Check component ownership on Token")
    for kind in ("PlayerMovement", "HookSwing", "TokenHealth", "PlayerWeapons",
                 "SmgPickup", "MinigunBoss", "EscapeExit"):
        if counts[kind] != 1:
            issues.append(f"Expected one {kind}, found {counts[kind]}")
    required = {
        "HookPickup": {"playerHook": "HookSwing", "marker": "GameObject"},
        "SmgPickup": {"playerWeapons": "PlayerWeapons", "marker": "GameObject"},
        "RetryZone": {"destination": "Transform"},
        "EscapeExit": {"boss": "MinigunBoss", "gate": "GameObject"},
        "MinigunBoss": {"player": "TokenHealth", "shotOrigin": "Transform"},
        "EnemyPullTutorial": {"playerHook": "HookSwing", "focusCamera": "Camera"},
        "ShieldPassageGate": {"guard": "ShieldSoldier", "gate": "GameObject"},
    }
    checkpoints, resets, gated_bosses, upgrades = 0, set(), set(), []
    reset_shields, passage_guards = set(), set()
    for key, kind in kinds.items():
        body = objects[key]
        for field, expected in required.get(kind, {}).items():
            if kinds.get(link(body, field)) != expected:
                issues.append(f"{kind} {key}: check {field} (expected {expected})")
        if kind == "EscapeExit":
            gated_bosses.add(link(body, "boss"))
        if kind == "ShieldPassageGate":
            passage_guards.add(link(body, "guard"))
        if kind == "HookPickup":
            upgrades.append("enemyPullUpgrade: 1" in body)
        if kind == "HookSwing":
            anchors = re.findall(r"^  - Point: \{fileID: (-?\d+)\}", body, re.M)
            print("Anchors:", len(anchors))
            if not anchors or any(kinds.get(a) != "Transform" for a in anchors):
                issues.append("Check hook anchor points")
            if "startWithHook: 0" not in body:
                issues.append("Check hook availability before pickup")
        if kind == "RetryZone" and "<IsCheckpoint>k__BackingField: 1" in body:
            checkpoints += 1
            resets.add(link(body, "boss"))
            for field, expected in (("encounter", "FirearmSoldier"), ("shieldEncounter", "ShieldSoldier")):
                for soldier in list_links(body, field):
                    if kinds.get(soldier) != expected:
                        issues.append(f"Checkpoint {key}: check {field} soldier {soldier} (expected {expected})")
            reset_shields.update(list_links(body, "shieldEncounter"))
    if kroskow:
        if checkpoints != 2:
            issues.append(f"Expected two Kroskow checkpoints, found {checkpoints}")
        if upgrades != [False]:
            issues.append("Kroskow needs one base hook pickup and no enemy pull pickup")
        for kind in ("EnemyPullTutorial", "ShieldPassageGate"):
            if counts[kind] != 1:
                issues.append(f"Expected one {kind}, found {counts[kind]}")
        for guard in sorted(passage_guards - reset_shields):
            issues.append(f"No checkpoint resets the shield soldier {guard} linked to the passage gate")
    elif sorted(upgrades) != [False, True]:
        issues.append("Check base hook and enemy pull pickup flags")
    for boss in sorted(gated_bosses):
        if kinds.get(boss) == "MinigunBoss" and boss not in resets:
            issues.append(f"No checkpoint resets the boss {boss} linked to an escape exit")
    print("Checkpoints:", checkpoints, "Hook pickups:", len(upgrades),
          "SMG pickups:", counts["SmgPickup"], "Exits:", counts["EscapeExit"])
    return issues


if __name__ == "__main__":
    path = Path(sys.argv[1]).resolve() if len(sys.argv) == 2 else None
    if not path or not path.is_relative_to(ASSETS) or path.suffix != ".unity" or not path.is_file():
        sys.exit("Supply one saved .unity scene under the project Assets folder")
    findings = scan(path.read_text(encoding="utf-8-sig"), kroskow=path.name == "Kroskow.unity")
    for finding in findings:
        print("REVIEW:", finding)
    print("Static findings:", len(findings))
    sys.exit(int(bool(findings)))
