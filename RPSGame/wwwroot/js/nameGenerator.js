import { NICE_NAMES } from "./constants.js";

export function pickNiceName(used) {
    const unused = NICE_NAMES.filter((name) => !used.has(name.toLowerCase()));
    let chosen;

    if (unused.length > 0) {
        chosen = unused[Math.floor(Math.random() * unused.length)];
    } else {
        const pick = () => NICE_NAMES[Math.floor(Math.random() * NICE_NAMES.length)];
        chosen = `${pick()} ${pick()}`;
        for (let i = 0; i < 20 && used.has(chosen.toLowerCase()); i++) {
            chosen = `${pick()} ${pick()}`;
        }
        if (used.has(chosen.toLowerCase())) {
            chosen = `${pick()} of ${pick()}`;
        }
    }

    used.add(chosen.toLowerCase());
    return chosen;
}
