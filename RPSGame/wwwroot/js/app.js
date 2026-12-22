import { UI_TEXT, PRESETS } from "./constants.js";
import { makeHash, generateSecretKey } from "./crypto.js";
import { getCircularOutcome } from "./rules.js";
import { pickNiceName } from "./nameGenerator.js";
import { askAiBot } from "./chatbot.js";

let score = 0;
let moves = [...PRESETS.classic];
let computerChoice = "";
let secretKey = "";
let currentHash = "";
let lastRound = null;
let dragIdx = null;

function applyStaticText() {
  document.title = UI_TEXT.pageTitle;
  const map = {
    firstHeader: UI_TEXT.firstHeader,
    settingsButton: UI_TEXT.settingsButton,
    secondHeader: UI_TEXT.secondHeader,
    thirdHeader: UI_TEXT.thirdHeader,
    hmacLabel: UI_TEXT.hmacLabel,
    computerMoveLabel: UI_TEXT.computerMoveLabel,
    vsId: UI_TEXT.vsId,
    userMoveLabel: UI_TEXT.userMoveLabel,
    resultLabel: UI_TEXT.resultLabel,
    scoreLabel: UI_TEXT.scoreLabel,
    verifyFairButton: UI_TEXT.verifyFairButton,
    chatbotHeader: UI_TEXT.chatbotHeader,
    sendButtonLabel: UI_TEXT.sendButton,
    verifyDisplayHeader: UI_TEXT.verifyDisplayHeader,
    secretKeyLabel: UI_TEXT.secretKeyLabel,
    committedHmacLabel: UI_TEXT.committedHmacLabel,
    recomputedHmacLabel: UI_TEXT.recomputedHmacLabel,
    statusLabel: UI_TEXT.statusLabel,
    fairAskAiButton: UI_TEXT.askAiButton,
    settingsAskAiButton: UI_TEXT.askAiButton,
    settingsHeader: UI_TEXT.settingsHeader,
    gameModeLabel: UI_TEXT.gameModeLabel,
    classicButton: UI_TEXT.classicButton,
    lizardButton: UI_TEXT.lizardButton,
    extendedButton: UI_TEXT.extendedButton,
    addmovesButton: UI_TEXT.addMovesButton,
    removemovesButton: UI_TEXT.removeMovesButton,
    randomizeNamesButton: UI_TEXT.randomizeNamesButton,
    doneButton: UI_TEXT.doneButton
  };

  Object.entries(map).forEach(([id, text]) => {
    const el = document.getElementById(id);
    if (el) el.textContent = text;
  });

  document.getElementById("typeQuestion").placeholder = UI_TEXT.questionPlaceholder;
}

function setSidebar(activeClass) {
  document.querySelector(".chat-screen")?.classList.toggle("is-hidden", activeClass !== "chat-screen");
  document.querySelector(".fairScreen")?.classList.toggle("is-hidden", activeClass !== "fairScreen");
  document.querySelector(".settingsScreen")?.classList.toggle("is-hidden", activeClass !== "settingsScreen");
}

function showChat() {
  setSidebar("chat-screen");
}

function renderMoveButtons() {
  const container = document.getElementById("moveButtons");
  container.innerHTML = "";

  moves.forEach((move) => {
    const btn = document.createElement("button");
    btn.type = "button";
    btn.className = "move-btn";
    btn.textContent = move;
    btn.addEventListener("click", () => playGame(move));
    container.appendChild(btn);
  });
}

async function newRound() {
  computerChoice = moves[Math.floor(Math.random() * moves.length)];
  secretKey = generateSecretKey();
  currentHash = await makeHash(secretKey, computerChoice);
  document.getElementById("hmacDisplay").textContent = currentHash;
}

function playGame(userChoice) {
  const outcome = getCircularOutcome(moves, userChoice, computerChoice);
  let result = UI_TEXT.tieResult;

  if (outcome === "win") {
    result = UI_TEXT.winResult;
    score += 1;
  } else if (outcome === "lose") {
    result = UI_TEXT.loseResult;
    score -= 1;
  }

  lastRound = {
    userMove: userChoice,
    move: computerChoice,
    key: secretKey,
    hash: currentHash,
    outcome
  };

  document.getElementById("computerMoveDisplay").textContent = computerChoice;
  document.getElementById("userMoveDisplay").textContent = userChoice;
  document.getElementById("resultDisplay").textContent = result;
  document.getElementById("scoreDisplay").textContent = score;

  newRound();
}

async function verifyFair() {
  if (!lastRound) return;
  const recomputed = await makeHash(lastRound.key, lastRound.move);

  setSidebar("fairScreen");
  document.getElementById("secretKey").textContent = lastRound.key;
  document.getElementById("committedHMAC").textContent = lastRound.hash;
  document.getElementById("recomputedHMAC").textContent = recomputed;
  document.getElementById("status").textContent =
    recomputed === lastRound.hash ? UI_TEXT.fairMatch : UI_TEXT.fairMismatch;
}

async function handleChat() {
  showChat();
  const input = document.getElementById("typeQuestion");
  const question = input.value.trim();
  if (!question) return;

  const box = document.getElementById("chatMessages");

  const userEl = document.createElement("div");
  userEl.className = "msg-user";
  userEl.textContent = `${question} 👤`;
  box.appendChild(userEl);

  const aiEl = document.createElement("div");
  aiEl.className = "msg-ai";
  aiEl.textContent = `🤖 ${UI_TEXT.aiThinking}`;
  box.appendChild(aiEl);

  input.value = "";
  box.scrollTop = box.scrollHeight;

  try {
    const lastSummary = lastRound
      ? `User played ${lastRound.userMove}, Computer played ${lastRound.move}, outcome: ${lastRound.outcome}`
      : null;
    const answer = await askAiBot(question, moves, lastSummary);
    aiEl.textContent = `🤖 ${answer}`;
  } catch {
    aiEl.textContent = `🤖 ${UI_TEXT.aiError}`;
  }

  box.scrollTop = box.scrollHeight;
}

function drawList() {
  const box = document.getElementById("moveList");
  box.innerHTML = "";

  moves.forEach((m, i) => {
    const row = document.createElement("div");
    row.className = "move-item";
    row.draggable = true;

    const handle = document.createElement("span");
    handle.textContent = "⋮⋮";

    const input = document.createElement("input");
    input.value = m;
    input.addEventListener("input", (e) => {
      moves[i] = e.target.value;
    });

    row.append(handle, input);
    row.addEventListener("dragstart", () => { dragIdx = i; });
    row.addEventListener("dragover", (e) => { e.preventDefault(); });
    row.addEventListener("drop", () => {
      if (dragIdx === null || dragIdx === i) return;
      const [picked] = moves.splice(dragIdx, 1);
      moves.splice(i, 0, picked);
      dragIdx = null;
      drawList();
    });
    box.appendChild(row);
  });
}

function openSettings() {
  drawList();
  setSidebar("settingsScreen");
}

function saveSettings() {
  const used = new Set();
  moves = moves.map((m) => {
    const cleaned = m.trim();
    if (cleaned) {
      used.add(cleaned.toLowerCase());
      return cleaned;
    }
    return pickNiceName(used);
  });

  showChat();
  renderMoveButtons();
  newRound();
}

function addMoves() {
  const used = new Set(moves.map((m) => m.trim().toLowerCase()).filter(Boolean));
  moves.push(pickNiceName(used), pickNiceName(used));
  drawList();
}

function removeMoves() {
  if (moves.length > 3) {
    moves.splice(-2, 2);
    drawList();
  }
}

function randomizeMoveNames() {
  const used = new Set();
  moves = moves.map(() => pickNiceName(used));
  drawList();
}

window.addEventListener("DOMContentLoaded", () => {
  applyStaticText();

  document.getElementById("settingsButton").addEventListener("click", openSettings);
  document.getElementById("verifyFairButton").addEventListener("click", verifyFair);
  document.getElementById("sendButton").addEventListener("click", handleChat);
  document.getElementById("typeQuestion").addEventListener("keydown", (e) => {
    if (e.key === "Enter" && !e.isComposing) handleChat();
  });
  document.getElementById("fairAskAiButton").addEventListener("click", showChat);
  document.getElementById("settingsAskAiButton").addEventListener("click", showChat);
  document.getElementById("classicButton").addEventListener("click", () => { moves = [...PRESETS.classic]; drawList(); });
  document.getElementById("lizardButton").addEventListener("click", () => { moves = [...PRESETS.lizard]; drawList(); });
  document.getElementById("extendedButton").addEventListener("click", () => { moves = [...PRESETS.extended]; drawList(); });
  document.getElementById("addmovesButton").addEventListener("click", addMoves);
  document.getElementById("removemovesButton").addEventListener("click", removeMoves);
  document.getElementById("randomizeNamesButton")?.addEventListener("click", randomizeMoveNames);
  document.getElementById("doneButton").addEventListener("click", saveSettings);

  renderMoveButtons();
  newRound();
});