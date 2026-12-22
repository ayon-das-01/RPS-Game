export function getCircularOutcome(moves, userMove, compMove) {
    const total = moves.length;
    const u = moves.findIndex((m) => m.toLowerCase() === userMove.toLowerCase());
    const c = moves.findIndex((m) => m.toLowerCase() === compMove.toLowerCase());
    if (u === -1 || c === -1 || u === c) return "tie";

    const diff = (c - u + total) % total;
    const half = (total - 1) / 2;
    return diff <= half ? "win" : "lose";
}