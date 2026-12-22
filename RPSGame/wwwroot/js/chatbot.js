export async function askAiBot(question, moves, lastRoundSummary) {
    const response = await fetch("/api/chat", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            question,
            moves,
            lastRoundSummary
        })
    });

    const data = await response.json();
    if (!response.ok) {
        throw new Error(data.error || `HTTP ${response.status}`);
    }
    return data.answer;
}
