// ---------- Helpers ----------
const $ = (id) => document.getElementById(id);
const setHidden = (id, hidden) => $(id).classList.toggle("hidden", hidden);

let studentId = ""; // saved when an account is created, prefilled in the room form

// Shows one screen. The progress circles only appear in the Seat Finder (2 steps).
const seatSteps = { filter: 1, seats: 2 };

function showScreen(name) {
  document.querySelectorAll(".screen").forEach((s) => s.classList.toggle("show", s.id === "screen-" + name));
  const step = seatSteps[name];
  setHidden("progress", !step);
  [1, 2].forEach((i) => {
    $("dot" + i).classList.toggle("active", i === step);
    $("dot" + i).classList.toggle("done", i < step);
  });
}

// Fills a box with tab buttons. pick(value) runs when a tab is clicked.
function renderTabs(box, items, selected, pick, isDisabled = () => false) {
  box.innerHTML = "";
  items.forEach(({ value, text }) => {
    const b = document.createElement("button");
    b.className = "tab";
    b.textContent = text;
    b.disabled = isDisabled(value);
    b.setAttribute("aria-pressed", value === selected);
    b.addEventListener("click", () => pick(value));
    box.appendChild(b);
  });
}

// ---------- Sign In ----------
let creating = false;

$("switchMode").addEventListener("click", (e) => {
  e.preventDefault();
  creating = !creating;
  setHidden("idRow", !creating);
  $("signinTitle").textContent = creating ? "Create account" : "Sign in with email";
  $("getStarted").textContent = creating ? "Create account" : "Get Started";
  $("switchText").textContent = creating ? "Already have an account?" : "First time here?";
  $("switchMode").textContent = creating ? "Sign in" : "Create account";
  $("signinError").textContent = "";
});

$("getStarted").addEventListener("click", () => {
  const email = $("email").value.trim();
  const error =
    !email.includes("@") || !email.includes(".") ? "Enter a valid email, for example name@student.msu.edu.my"
    : creating && !/^\d{12}$/.test($("regId").value.trim()) ? "Enter your 12-digit student ID."
    : !$("password").value ? "Enter your password."
    : "";
  $("signinError").textContent = error;
  if (error) return;
  if (creating) studentId = $("regId").value.trim();
  showScreen("menu");
});

// ---------- Menu (two separate functions) ----------
$("goSeat").addEventListener("click", () => showScreen("filter"));

$("goRoom").addEventListener("click", () => {
  if (!$("studentId").value) $("studentId").value = studentId;
  renderRooms();
  showScreen("rooms");
});

document.querySelectorAll(".back-menu").forEach((b) =>
  b.addEventListener("click", () => {
    // Clear half-finished room booking when leaving
    selectedRoom = null;
    setHidden("bookForm", true);
    $("roomStatus").textContent = "";
    showScreen("menu");
  }));

// ---------- Seat Finder data ----------
// Simulated data (no backend). Same floors, seat types and power rules as the VB project.
const floors = ["Floor 1", "Panas", "Floor 2", "Floor 3"];
const silentFloors = ["Floor 2", "Floor 3"]; // Floor 1 and Panas are talking zones
const zoneInfo = {
  "Floor 1": "Floor 1 is a talking zone. Desks have power, tables and sofas do not.",
  "Panas": "Panas Cafe is a talking zone. Only tables 1 and 2 have power.",
  "Floor 2": "Floor 2 is a silent zone. Desks have power, tables do not.",
  "Floor 3": "Floor 3 is a silent zone. Desks have power, tables do not.",
};

// [floor, kind, first number, count, hasPower]
const seatRuns = [
  ["Floor 1", "Desk", 1, 30, true], ["Floor 1", "Table", 1, 10, false], ["Floor 1", "Sofa", 1, 2, false],
  ["Panas", "Table", 1, 2, true], ["Panas", "Table", 3, 12, false], ["Panas", "Chair", 1, 12, false],
  ["Floor 2", "Desk", 1, 28, true], ["Floor 2", "Table", 1, 8, false],
  ["Floor 3", "Desk", 1, 56, true], ["Floor 3", "Table", 1, 11, false],
];

const seats = [];
seatRuns.forEach(([floor, kind, first, count, power]) => {
  for (let number = first; number < first + count; number++) {
    // Fixed pattern so the map looks the same every time: 2 in 5 taken, 1 in 5 booked
    const roll = (number * 7 + floor.length * 3 + kind.length) % 5;
    seats.push({
      id: seats.length, floor, kind, number, power,
      state: roll <= 1 ? "taken" : roll === 2 ? "booked" : "free",
    });
  }
});

let currentFloor = "";
let currentKind = "";
let pendingSeat = null;

function floorAllowed(floor) {
  const noise = $("noise").value;
  return noise === "" || (noise === "Silent") === silentFloors.includes(floor);
}

function powerMatches(seat) {
  const p = $("power").value;
  return p === "" || (p === "With") === seat.power;
}

// ---------- Seat Finder page 1: Filters ----------
// Locations that clash with the chosen noise level cannot be picked
$("noise").addEventListener("change", () => {
  [...$("zone").options].forEach((o) => (o.disabled = o.value !== "" && !floorAllowed(o.value)));
  if ($("zone").selectedOptions[0].disabled) $("zone").value = "";
});

$("showSeats").addEventListener("click", () => {
  currentFloor = $("zone").value || floors.find(floorAllowed);
  currentKind = "";
  $("seatStatus").textContent = "";
  $("filterSummary").textContent = [
    $("noise").selectedOptions[0].text, $("power").selectedOptions[0].text, $("zone").selectedOptions[0].text,
  ].join(" \u00B7 ");
  showScreen("seats");
  renderSeatScreen();
});

// ---------- Seat Finder page 2: Seat map ----------
function renderSeatScreen() {
  renderTabs($("floorTabs"), floors.map((f) => ({ value: f, text: f })), currentFloor,
    (f) => { currentFloor = f; currentKind = ""; renderSeatScreen(); },
    (f) => !floorAllowed(f));

  const onFloor = seats.filter((s) => s.floor === currentFloor && powerMatches(s));
  const kinds = [...new Set(onFloor.map((s) => s.kind))]; // only seat types that match the power filter
  if (!kinds.includes(currentKind)) currentKind = kinds[0];
  renderTabs($("kindTabs"), kinds.map((k) => ({ value: k, text: k + "s" })), currentKind,
    (k) => { currentKind = k; renderSeatScreen(); });

  const shown = onFloor.filter((s) => s.kind === currentKind && (!$("freeOnly").checked || s.state === "free"));

  $("availCount").textContent = onFloor.filter((s) => s.state === "free").length;
  $("zoneNote").textContent = zoneInfo[currentFloor] + " Seat counts are simulated.";
  $("seatHint").textContent = shown.length ? "Tap a green seat to choose it. A \u26A1 means the seat has power." : "";
  $("seatMap").innerHTML = shown.length
    ? shown.map((s) => `<button class="seat ${s.state}${s.power ? " power" : ""}" data-id="${s.id}"
        aria-label="${s.kind} ${s.number}, ${s.state}, ${s.power ? "has power" : "no power"}"
        ${s.state === "free" ? "" : "disabled"}>${s.kind[0]}${s.number}</button>`).join("")
    : `<p class="small empty">No seats match these filters. Try another seat type or location.</p>`;
}

$("freeOnly").addEventListener("change", renderSeatScreen);
$("changeFilters").addEventListener("click", () => showScreen("filter"));

// One listener for the whole seat map (disabled buttons never fire clicks)
$("seatMap").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-id]");
  if (!btn) return;
  pendingSeat = seats[btn.dataset.id];
  $("seatSummary").innerHTML = `
    <li>Seat type: ${pendingSeat.kind} ${pendingSeat.number}</li>
    <li>Location: ${pendingSeat.floor}</li>
    <li>Noise: ${silentFloors.includes(pendingSeat.floor) ? "Silent zone" : "Talking zone"}</li>
    <li>Power plug: ${pendingSeat.power ? "With power" : "Without power"}</li>`;
  setHidden("seatModal", false);
});

$("seatNo").addEventListener("click", () => setHidden("seatModal", true));

$("seatYes").addEventListener("click", () => {
  pendingSeat.state = "booked";
  $("seatStatus").innerHTML = `<strong>Seat confirmed.</strong> ${pendingSeat.floor}, ${pendingSeat.kind} ${pendingSeat.number}.`;
  setHidden("seatModal", true);
  renderSeatScreen();
});

// ---------- Discussion Room Booking ----------
const rooms = ["free", "taken", "booked", "taken", "taken", "booked", "taken", "taken"]
  .map((state, i) => ({ n: i + 1, state }));
const timeSlots = ["08:00 - 09:00", "10:00 - 11:00", "14:00 - 15:00"];
let selectedRoom = null;
let groupSize = 4;
let slot = null; // { text, start, end }

function renderRooms() {
  $("roomMap").innerHTML = rooms.map((r, i) => `
    <button class="room ${r.state}${selectedRoom === r ? " selected" : ""}" data-i="${i}"
      aria-label="Room ${r.n}, ${r.state}" ${r.state === "free" ? "" : "disabled"}>${r.n}</button>`).join("");
  $("roomCount").textContent = rooms.filter((r) => r.state === "free").length;
  $("bookBtn").disabled = !selectedRoom;
}

$("roomMap").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-i]");
  if (!btn) return;
  selectedRoom = rooms[btn.dataset.i];
  setHidden("bookForm", true);
  renderRooms();
});

function updateGroup(change) {
  groupSize = Math.min(8, Math.max(4, groupSize + change));
  $("groupSize").textContent = groupSize;
  $("minus").disabled = groupSize === 4;
  $("plus").disabled = groupSize === 8;
}
$("minus").addEventListener("click", () => updateGroup(-1));
$("plus").addEventListener("click", () => updateGroup(1));
updateGroup(0);

// Time slots: only one can be chosen, and it limits the start and end times
$("slotList").innerHTML = timeSlots.map((text) =>
  `<label class="slot"><input type="radio" name="slot" value="${text}"> ${text}</label>`).join("");

$("slotList").addEventListener("change", (e) => {
  const [start, end] = e.target.value.split(" - ");
  slot = { text: e.target.value, start, end };
  [["startTime", start], ["endTime", end]].forEach(([id, value]) => {
    Object.assign($(id), { min: start, max: end, value, disabled: false });
  });
});

$("bookBtn").addEventListener("click", () => {
  slot = null;
  document.querySelectorAll("input[name=slot]").forEach((r) => (r.checked = false));
  ["startTime", "endTime"].forEach((id) => Object.assign($(id), { value: "", disabled: true }));
  $("formRoom").textContent = selectedRoom.n;
  $("roomStatus").textContent = "";
  $("formError").textContent = "";
  setHidden("bookForm", false);
});

const minutes = (t) => {
  const [h, m] = t.split(":").map(Number);
  return h * 60 + m;
};

$("reviewBtn").addEventListener("click", () => {
  const id = $("studentId").value.trim();
  const start = $("startTime").value;
  const end = $("endTime").value;
  const error =
    !slot ? "Choose a time slot."
    : !/^\d{12}$/.test(id) ? "Enter your 12-digit student ID."
    : !start || !end ? "Choose a start time and an end time."
    : minutes(start) < minutes(slot.start) || minutes(end) > minutes(slot.end) ? `Choose times inside the slot ${slot.text}.`
    : minutes(end) <= minutes(start) ? "The end time must be after the start time."
    : "";
  $("formError").textContent = error;
  if (error) return;

  $("summary").innerHTML = `
    <li>Room: ${selectedRoom.n} (Floor 2)</li>
    <li>Group size: ${groupSize}</li>
    <li>Slot: ${slot.text}</li>
    <li>Time: ${start} to ${end} (${minutes(end) - minutes(start)} min)</li>
    <li>Student ID: ${id}</li>`;
  setHidden("roomModal", false);
});

$("roomBack").addEventListener("click", () => setHidden("roomModal", true));

$("roomConfirm").addEventListener("click", () => {
  selectedRoom.state = "booked";
  $("roomStatus").innerHTML = `<strong>Booking confirmed.</strong> Room ${selectedRoom.n}, ${$("startTime").value} to ${$("endTime").value}, group of ${groupSize}.`;
  selectedRoom = null;
  setHidden("roomModal", true);
  setHidden("bookForm", true);
  renderRooms();
});
