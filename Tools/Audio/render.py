"""Render the original T11-A sounds from the repository root with NumPy and SoundFile."""
from pathlib import Path
import numpy as np
import soundfile as sf

ROOT = Path("AI_Driven_CaveOfGold/Assets/Audio/Resources/Audio")
RATE = 44100
rng = np.random.default_rng(1104)


def time(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def noise(t, cutoff):
    # Circular filtering also preserves the seam in the ambient beds.
    spectrum = np.fft.rfft(rng.standard_normal(len(t)))
    freqs = np.fft.rfftfreq(len(t), 1 / RATE)
    return np.fft.irfft(spectrum / (1 + (freqs / cutoff)**2), len(t))


def tone(t, start, end=None):
    end = start if end is None else end
    return np.sin(2 * np.pi * t * (start + (end - start) * t / (2 * len(t) / RATE)))


def save(folder, name, data, peak):
    path = ROOT / folder / (name + (".wav" if folder == "SFX" else ".ogg"))
    path.parent.mkdir(parents=True, exist_ok=True)
    data = data * (peak / np.max(np.abs(data)))
    if folder != "SFX":
        # Keep the encoder's first and last packets continuous at the loop point.
        fade = np.linspace(0, 1, round(.024 * RATE))[:, None]**2
        data[:len(fade)] *= fade
        data[-len(fade):] *= fade[::-1]
    channels = 1 if data.ndim == 1 else data.shape[1]
    subtype = "PCM_16" if folder == "SFX" else "VORBIS"
    compression = None if folder == "SFX" else .18
    with sf.SoundFile(path, "w", RATE, channels, subtype=subtype, compression_level=compression) as output:
        for offset in range(0, len(data), 4096):
            output.write(data[offset:offset+4096].astype("float32"))
    decoded, _ = sf.read(path)
    assert len(decoded) == len(data) and np.max(abs(decoded)) < .95, path
    if folder != "SFX":
        assert np.max(abs(decoded[0] - decoded[-1])) < .015, path
    print(path.stem, round(len(data)/RATE, 2), round(np.max(abs(decoded)), 3))


def effect(name, data, peak=.53):
    t = np.arange(len(data)) / RATE
    data *= np.minimum(1, t * 900) * np.minimum(1, (t[-1] - t) * 70)
    save("SFX", "SFX_" + name, data, peak)


def thud(t, pitch, decay):
    return (tone(t, pitch, pitch*.32) + .65*noise(t, 850) + .28*noise(t, 4200)) * np.exp(-t*decay)


def metal(t, pitch, decay):
    return sum(tone(t, pitch * h) / h for h in (1, 1.47, 2.13, 3.8, 5.24)) * np.exp(-t*decay)


def chime(name, notes, spacing=.09, tail=.32):
    data = np.zeros(round(RATE * (spacing*(len(notes)-1) + tail)))
    for i, note in enumerate(notes):
        start = round(i * spacing * RATE)
        t = time(tail)
        pitch = 440 * 2**((note - 69)/12)
        brass = tone(t, pitch) + .46*tone(t, 2*pitch) + .18*tone(t, 3*pitch)
        data[start:start+len(t)] += (brass + .19*metal(t, pitch*2, 17)) * np.exp(-t*4/tail)
    effect(name, data, .42)


def exertion():
    # A breath-led grunt, a short break and a quieter, falling exhalation.
    t = time(.54)
    contour = np.interp(t, [0, .04, .09, .17, .24, .31, .36, .44, .54],
                        [107, 128, 166, 142, 96, 109, 119, 98, 78])
    contour += 3.5*tone(t, 24) + 3*tone(t, 8.6) + 24*noise(t, 32)
    phase = np.cumsum(contour) * (2*np.pi/RATE)
    mouth = np.interp(t, [0, .09, .18, .23, .33, .42, .54], [440, 680, 555, 395, 480, 640, 445])
    voice = np.zeros_like(t)
    for harmonic in range(1, 26):
        hz = contour*harmonic
        response = (np.exp(-((hz-mouth)/135)**2) +
                    .46*np.exp(-((hz-1120)/198)**2) +
                    .22*np.exp(-((hz-2450)/260)**2))
        voice += np.sin(phase*harmonic + .16*tone(t, 38))*response/harmonic**.75
    breath = noise(t, 2800) - noise(t, 370)*.65
    envelope = np.interp(t, [0, .035, .067, .107, .17, .218, .263, .29, .347, .385, .46, .54],
                         [0, .26, .72, 1, .72, .13, .01, .06, .37, .46, .19, 0])
    air = np.interp(t, [0, .035, .1, .21, .26, .33, .47, .54], [0, .44, .08, .23, 0, .13, .27, 0])
    effect("Voice_Effort", voice*envelope + breath*air, .58)


def cable_sounds():
    # Friction, irregular pawl clicks and short, damped mechanical contacts.
    def contact(t, start, weight, hard=False):
        elapsed = np.maximum(0, t-start)
        transients = noise(t, 6900)*np.exp(-elapsed*210)
        housing = noise(t, 1100)*np.exp(-elapsed*66)
        resonance = np.sin(2*np.pi*elapsed*(625 if hard else 215))*np.exp(-elapsed*53)
        return weight * (t >= start) * (transients + housing + .45*resonance)

    for name, length, speed in [("Launch", .19, 86), ("Retract", .29, 64), ("Pull", .39, 37),
                                ("Swing", 1, 0), ("Climb", 1, 43)]:
        t = time(length)
        friction = noise(t, 2600) - .62*noise(t, 400)
        sound = friction * (.62 + .38*tone(t, 7))
        if speed:
            # A loaded reel slows as the hook docks.
            at = .012
            while at < length - .025:
                sound += contact(t, at, .28, True)
                at += rng.uniform(.85, 1.15) * (1 + .46*at/length) / speed
        if name == "Launch":
            sound *= .7*np.exp(-t*13)
            sound += 1.6*thud(t, 230, 53) + contact(t, .009, 1.25)
            sound += noise(t, 6900)*np.exp(-t*23)
        elif name in ("Retract", "Pull"):
            sound *= .78*np.sin(np.pi*t/length)**.48
            sound += contact(t, length-.054, .84) + contact(t, length-.031, .44, True)
        elif name == "Swing":
            sound = .5*noise(t, 460) + .15*friction
            sound += contact(t, .25, .17) + contact(t, .71, .13)
        effect("Hook_"+name, sound, .24 if length == 1 else .57)
    for name, duration, weight in [("Attach", .19, 1), ("Detach", .11, .55)]:
        t = time(duration)
        sound = contact(t, .002, weight, True) + contact(t, .024, .65)
        sound += contact(t, .046, .42, True) + .24*thud(t, 195, 45)
        effect("Hook_"+name, sound, .55)


def reports():
    for name, pitch, length in [("Revolver", 141, .56), ("SMG", 280, .16),
                                ("Rifle", 185, .39), ("Minigun", 102, .22)]:
        t = time(length)
        blast = 2.1*thud(t, pitch, 23) + 1.3*noise(t, 10500)*np.exp(-t*53)
        blast += .56*noise(t, 1300)*np.exp(-t*6/length)
        # Diffuse reflections of the report only. Surface feedback is a separate event.
        for delay in (.042, .087):
            offset = round(delay*RATE)
            blast[offset:] += .15*blast[:-offset]
        effect(name+"_Fire", np.tanh(blast*1.55), .78)


def effects():
    for name, length, pitch, decay in [
        ("Step", .17, 144, 28), ("Land", .32, 98, 15), ("Impact_Solid", .22, 195, 22),
        ("Impact_Soft", .2, 122, 19), ("Hit", .24, 103, 18), ("PlayerDeath", .77, 78, 6),
        ("SoldierDeath", .58, 116, 9), ("BossDeath", 1.65, 63, 3.6)]:
        t = time(length)
        sound = thud(t, pitch, decay)
        if "Death" in name:
            sound += .55*metal(t, pitch*3, decay*.8)
        effect(name, sound)
    reports()
    cable_sounds()
    exertion()
    for name, pitch, length in [("Impact_Metal", 1040, .24), ("Guard", 535, .47),
                                ("ArmorBreak", 215, 1.17), ("Hook_ShieldBreak", 364, .54),
                                ("Switch", 710, .22),
                                ("RifleRaise", 365, .48),
                                ("Drop", 275, .38), ("Aim", 920, .11)]:
        t = time(length)
        sound = metal(t, pitch, 4/length) + .72*thud(t, pitch*.45, 36)
        if name in ("ArmorBreak", "Switch", "RifleRaise", "Hook_ShieldBreak"):
            offset = round(length*.37*RATE)
            sound[offset:] += .78*metal(t[:-offset], pitch*1.51, 7/length)
        effect(name, sound)
    for name, start, end, length in [
        ("Fall", 335, 88, .36),
        ("SpinUp", 34, 185, 1.5), ("SpinDown", 185, 31, .62)]:
        t = time(length)
        wind = noise(t, 2500) * (.5 + .4*tone(t, 38))
        sound = wind + tone(t, start, end) + .44*tone(t, start*3, end*3)
        if name.startswith("Spin"):
            sound += .7*tone(t, start*5, end*5) + .45*noise(t, 6000)
        effect(name, sound * np.sin(np.pi*t/length)**.55)
    for name, pitch, duration in [("Pain", 179, .35),
                                  ("SoldierPain", 119, .32), ("SoldierDeath", 115, .65)]:
        t = time(duration)
        phase = 2*np.pi*t*(pitch - pitch*.23*t/duration) + .38*tone(t, 21)
        voice = sum(np.sin(phase*h) * (np.exp(-((h*pitch-610)/260)**2) +
                    .52*np.exp(-((h*pitch-1210)/360)**2))/h for h in range(1, 15))
        effect("Voice_"+name, (voice + noise(t, 2200)*.14)*np.sin(np.pi*t/duration)**.65, .35)
    t = time(.84)
    heart = thud(t, 89, 24)
    heart[7938:] += .71*thud(t[:-7938], 72, 28)
    effect("Heartbeat", heart, .42)
    for name, notes in [("UI_Hover", [74]), ("UI_Select", [69, 74]), ("UI_Confirm", [74, 81]),
                        ("UI_Cancel", [74, 67]), ("UI_Pause", [69, 62]), ("UI_Resume", [62, 69]),
                        ("UI_Tutorial", [67, 72]), ("Retry", [62, 65, 69]), ("Gate", [50, 57]),
                        ("HookPickup", [62, 69, 74]), ("SmgPickup", [57, 64, 69]),
                        ("PullUnlock", [65, 72, 77]), ("Checkpoint", [50, 57, 62, 69]),
                        ("Escape", [57, 62, 66])]:
        chime(name, notes, .065 if name.startswith("UI") else .14, .17 if name.startswith("UI") else .55)
    chime("Defeat", [65, 62, 57, 50], .15, .53)
    chime("Victory", [50, 57, 62, 66, 69, 74], .31, 1.35)


def ambience():
    t = time(24)
    for name, cutoff in [("Kroskow", 320), ("Tunnel", 135), ("Bridge", 460)]:
        channels = []
        for side in (0, 1):
            gust = .6 + .3*tone(t, 3/24) + .1*tone(t, 7/24)
            wind = noise(t, cutoff)*gust + .48*noise(t, 92)
            if name == "Kroskow":
                wind += .19*noise(t, 4800)*(.5 + .5*tone(t, 13/24))**4
                wind += .19*tone(t, 63) + .09*tone(t, 95)
                for start in (5, 8):
                    bell = time(5)
                    index = start*RATE + side*420
                    wind[index:index+len(bell)] += .28*metal(bell, 392, 1.5)*np.minimum(1, bell*60)
            elif name == "Bridge":
                wind += .23*noise(t, 3400)*gust**3
            else:
                wind += .13*tone(t, 57) + .07*tone(t, 83)
            channels.append(wind)
        save("Ambience", "AMB_"+name, np.column_stack(channels), .55)


def score():
    # D minor, eight bars. The same descending figure returns over different bass lines.
    for name, beat, roots, melody in [
        ("Menu", .95, [38, 34, 41, 36, 38, 34, 31, 33], [69, 65, 64, 62, 65, 67, 64, 57]),
        ("Kroskow", .86, [38, 36, 34, 31, 38, 41, 34, 33], [62, 69, 65, 64, 62, 60, 58, 57]),
        ("Combat", .59, [38, 38, 34, 36, 38, 38, 31, 33], [69, 65, 64, 62, 69, 70, 67, 64]),
        ("Warden", .48, [26, 27, 26, 33, 26, 34, 31, 25], [62, 63, 69, 65, 62, 70, 67, 61])]:
        bar = round(beat*4*RATE)
        mix = np.zeros((bar*8, 2))

        def add(start, data, gain, pan=0):
            indices = (start + np.arange(len(data))) % len(mix)
            mix[indices] += data[:, None] * [gain*(1-pan), gain*(1+pan)]

        def strings(start, note, duration, gain, pan, attack=.4):
            t = time(duration)
            freq = 440*2**((note-69)/12)
            phase = 2*np.pi*freq*t + .16*tone(t, 4.7)
            ensemble = sum(np.sin(phase*h + tone(t, .24*h)*.42)/h**1.4 for h in range(1, 7))
            ensemble += .5*tone(t, freq*.997) + .33*tone(t, freq*1.004)
            envelope = np.minimum(1, t/attack)*np.minimum(1, (duration-t)/.6)
            add(start, ensemble*envelope, gain, pan)

        for i, root in enumerate(roots):
            start = i*bar
            third = 3 if root in (38, 31, 26, 33) else 4
            strings(start, root, beat*4.9, .29, -.1)
            strings(start, root+12+third, beat*4.8, .14, -.36)
            strings(start, root+19, beat*4.9, .15, .34)
            strings(start+bar//4, melody[i], beat*3.9, .19, .12)
            if name == "Menu":
                strings(start+bar//2, melody[i]+12, beat*2.5, .09, .42, .08)
            if name != "Menu":
                for j in range(8 if name != "Kroskow" else 4):
                    fraction = j/(8 if name != "Kroskow" else 4)
                    note = root + [12, 19, 24, 19][j%4]
                    strings(start+round(bar*fraction), note, beat*1.35, .17, -.2, .035)
            if name in ("Combat", "Warden"):
                for j in (0, 3, 6):
                    t = time(.48)
                    add(start+j*bar//8, thud(t, 83 if name == "Combat" else 62, 12), .39)
                for j in (2, 5, 7):
                    t = time(.23)
                    add(start+j*bar//8, noise(t, 5400)*np.exp(-t*19), .27, .22)
            if name == "Warden":
                strings(start, root+7, beat*3.8, .34, .12, .06)
                strings(start+bar//2, melody[i]-12, beat*2.7, .24, -.26, .06)
        # Wrap delayed reflections at the bar boundary to preserve the reverb tail.
        dry = mix.copy()
        for delay, gain in [( .089, .21), (.164, .15), (.293, .12), (.53, .08), (.91, .04)]:
            mix += gain*np.roll(dry[:, ::-1], round(delay*RATE), axis=0)
        save("Music", "MUS_"+name, mix, .66)


if __name__ == "__main__":
    effects()
    ambience()
    score()
