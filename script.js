// ---------- Helpers ----------
const $ = (id) => document.getElementById(id);
const setHidden = (id, hidden) => $(id).classList.toggle("hidden", hidden);

let studentId = ""; // saved when an account is created, prefilled in the room form
let mySeat = null;  // the seat this user has booked
let myRoom = null;  // { room, start, end, size } for the room this user has booked
let cancelling = ""; // "seat" or "room" while the cancel pop-up is open

// Shows one screen. Progress circles: Seat Finder has 2 steps, Room Booking has 3.
const flowSteps = { filter: [1, 2], seats: [2, 2], rooms: [1, 3], slots: [2, 3], details: [3, 3] };

function showScreen(name) {
  document.querySelectorAll(".screen").forEach((s) => s.classList.toggle("show", s.id === "screen-" + name));
  if (name === "menu") renderBookings();
  const [step, total] = flowSteps[name] || [0, 0];
  setHidden("progress", !step);
  $("progress").innerHTML = Array.from({ length: total }, (_, i) =>
    `<li class="dot${i + 1 === step ? " active" : ""}${i + 1 < step ? " done" : ""}">Step ${i + 1} of ${total}</li>`).join("");
}

// ---------- Text size ----------
$("textSize").addEventListener("click", () => {
  const large = document.documentElement.classList.toggle("large-text");
  $("textSize").textContent = large ? "Normal text" : "Larger text";
  $("textSize").setAttribute("aria-pressed", large);
});

// ---------- Sign In ----------
let creating = false;

$("showPw").addEventListener("change", (e) => {
  $("password").type = e.target.checked ? "text" : "password";
});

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
  renderRooms();
  showScreen("rooms");
});

document.querySelectorAll(".back-menu").forEach((b) =>
  b.addEventListener("click", () => {
    // Forget a half-finished room choice when leaving
    selectedRoom = null;
    showScreen("menu");
  }));

// ---------- Your bookings (menu) and cancel ----------
function renderBookings() {
  const rows = [];
  if (mySeat) rows.push(["seat", `Seat: ${mySeat.kind} ${mySeat.number}, ${mySeat.floor}`]);
  if (myRoom) rows.push(["room", `Room ${myRoom.room.n}: ${myRoom.start} to ${myRoom.end}, group of ${myRoom.size}`]);
  $("myBookingList").innerHTML = rows.map(([type, text]) => `
    <div class="booking-row"><span>${text}</span>
      <button class="btn ghost" data-cancel="${type}" aria-label="Cancel ${text}">Cancel</button></div>`).join("");
  setHidden("myBookings", !rows.length);
}

$("myBookingList").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-cancel]");
  if (!btn) return;
  cancelling = btn.dataset.cancel;
  $("cancelText").textContent = btn.getAttribute("aria-label").replace("Cancel ", "") + ".";
  setHidden("cancelModal", false);
});

$("cancelNo").addEventListener("click", () => setHidden("cancelModal", true));

$("cancelYes").addEventListener("click", () => {
  if (cancelling === "seat") { mySeat.state = "free"; mySeat = null; }
  else { myRoom.room.state = "free"; myRoom = null; }
  setHidden("cancelModal", true);
  renderBookings();
});

// ---------- Seat Finder data ----------
// Simulated data (no backend). Same floors, seat types and power rules as the VB project.
const silentFloors = ["Floor 2", "Floor 3"]; // Floor 1 and Panas are talking zones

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
    // Fixed pattern so the list looks the same every time: 2 in 5 taken, 1 in 5 booked
    const roll = (number * 7 + floor.length * 3 + kind.length) % 5;
    seats.push({
      id: seats.length, floor, kind, number, power,
      state: roll <= 1 ? "taken" : roll === 2 ? "booked" : "free",
    });
  }
});

const PAGE = 5; // seats shown at a time
let visible = PAGE;
let pendingSeat = null;

function floorAllowed(floor) {
  const noise = $("noise").value;
  return noise === "" || (noise === "Silent") === silentFloors.includes(floor);
}

// Free seats that match all three filters
function matchingSeats() {
  const power = $("power").value;
  const zone = $("zone").value;
  return seats.filter((s) =>
    s.state === "free" && floorAllowed(s.floor) && (!zone || s.floor === zone) &&
    (power === "" || (power === "With") === s.power));
}

// ---------- Seat Finder page 1: Filters ----------
// Locations that clash with the chosen noise level cannot be picked
$("noise").addEventListener("change", () => {
  [...$("zone").options].forEach((o) => {
    o.dataset.label = o.dataset.label || o.text;
    o.disabled = o.value !== "" && !floorAllowed(o.value);
    o.text = o.dataset.label + (o.disabled ? " (not available)" : "");
  });
  if ($("zone").selectedOptions[0].disabled) $("zone").value = "";
  const noise = $("noise").value;
  $("zoneHint").textContent =
    noise === "Silent" ? "Floor 1 and Panas Cafe are talking zones, so they are not available with Silent."
    : noise === "Talking" ? "Floor 2 and Floor 3 are silent zones, so they are not available with Talking."
    : "";
});

$("showSeats").addEventListener("click", () => {
  visible = PAGE;
  $("seatStatus").textContent = "";
  $("filterSummary").textContent = [
    $("noise").selectedOptions[0].text, $("power").selectedOptions[0].text, $("zone").selectedOptions[0].text,
  ].join(" \u00B7 ");
  showScreen("seats");
  renderSeatScreen();
});

// ---------- Seat Finder page 2: Free seats ----------
function renderSeatScreen() {
  const free = matchingSeats();
  $("seatCounter").innerHTML = `<strong>${free.length}</strong> free seat${free.length === 1 ? "" : "s"}`;
  $("seatList").innerHTML = free.length
    ? free.slice(0, visible).map((s) => `
        <button class="card" data-id="${s.id}">
          <span class="card-name">${s.kind} ${s.number}</span>
          <span class="card-info">Free \u00B7 ${s.floor} \u00B7 ${s.power ? "With power" : "No power"}</span>
        </button>`).join("")
    : `<p>No free seats match your filters. Tap "Change filters" to try again.</p>`;
  setHidden("moreSeats", free.length <= visible);
}

$("moreSeats").addEventListener("click", () => {
  visible += PAGE;
  renderSeatScreen();
});
$("changeFilters").addEventListener("click", () => showScreen("filter"));

// One listener for the whole seat list
$("seatList").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-id]");
  if (!btn) return;
  pendingSeat = seats[btn.dataset.id];
  $("seatSummary").innerHTML = `
    <li>Seat type: ${pendingSeat.kind} ${pendingSeat.number}</li>
    <li>Location: ${pendingSeat.floor}</li>
    <li>Noise: ${silentFloors.includes(pendingSeat.floor) ? "Silent zone" : "Talking zone"}</li>
    <li>Power plug: ${pendingSeat.power ? "With power" : "Without power"}</li>
    ${mySeat ? `<li><strong>This replaces your current seat (${mySeat.kind} ${mySeat.number}, ${mySeat.floor}).</strong></li>` : ""}`;
  setHidden("seatModal", false);
});

$("seatNo").addEventListener("click", () => setHidden("seatModal", true));

$("seatYes").addEventListener("click", () => {
  if (mySeat) mySeat.state = "free";
  pendingSeat.state = "booked";
  mySeat = pendingSeat;
  $("seatStatus").textContent = `Seat confirmed: ${pendingSeat.kind} ${pendingSeat.number}, ${pendingSeat.floor}.`;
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

const minutes = (t) => {
  const [h, m] = t.split(":").map(Number);
  return h * 60 + m;
};

// Page 1: free rooms. Tapping a room goes straight to page 2.
function renderRooms() {
  const free = rooms.filter((r) => r.state === "free");
  $("roomCounter").innerHTML = `<strong>${free.length}</strong> free room${free.length === 1 ? "" : "s"}`;
  $("roomList").innerHTML = free.length
    ? free.map((r) => `
        <button class="card" data-i="${rooms.indexOf(r)}">
          <span class="card-name">Room ${r.n}</span>
          <span class="card-info">Free \u00B7 Floor 2 \u00B7 Fits 4 to 8 people</span>
        </button>`).join("")
    : "<p>No free rooms right now.</p>";
}

$("roomList").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-i]");
  if (!btn) return;
  selectedRoom = rooms[btn.dataset.i];
  $("slotRoom").textContent = `Room ${selectedRoom.n}, Floor 2`;
  showScreen("slots");
});

// Page 2: time slots. Tapping a slot goes to page 3.
$("slotList").innerHTML = timeSlots.map((text) => `
  <button class="card" data-slot="${text}">
    <span class="card-name">${text}</span>
    <span class="card-info">Available \u00B7 1 hour</span>
  </button>`).join("");

// Start minutes: 00 to 55 in steps of 5
$("startMin").innerHTML = Array.from({ length: 12 }, (_, i) => {
  const m = String(i * 5).padStart(2, "0");
  return `<option value="${m}">${m}</option>`;
}).join("");

$("slotList").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-slot]");
  if (!btn) return;
  const [start, end] = btn.dataset.slot.split(" - ");
  slot = { text: btn.dataset.slot, start, end };
  $("detailSummary").textContent = `Room ${selectedRoom.n}, ${slot.text}`;
  $("startHour").textContent = start.split(":")[0]; // the hour is fixed
  $("startMin").value = "00";
  $("endText").textContent = end;
  $("replaceNote").textContent = myRoom ? `Booking this replaces your current booking (Room ${myRoom.room.n}).` : "";
  $("formError").textContent = "";
  if (!$("studentId").value) $("studentId").value = studentId;
  showScreen("details");
});

$("slotsBack").addEventListener("click", () => showScreen("rooms"));
$("detailsBack").addEventListener("click", () => showScreen("slots"));

// Page 3: group size, student ID and start minutes
function updateGroup(change) {
  groupSize = Math.min(8, Math.max(4, groupSize + change));
  $("groupSize").textContent = groupSize;
  $("minus").disabled = groupSize === 4;
  $("plus").disabled = groupSize === 8;
}
$("minus").addEventListener("click", () => updateGroup(-1));
$("plus").addEventListener("click", () => updateGroup(1));
updateGroup(0);

$("studentId").addEventListener("input", () => ($("formError").textContent = ""));

$("confirmBtn").addEventListener("click", () => {
  const id = $("studentId").value.trim();
  if (!/^\d{12}$/.test(id)) {
    $("formError").textContent = "Enter your 12-digit student ID.";
    return;
  }
  $("formError").textContent = "";

  const start = `${$("startHour").textContent}:${$("startMin").value}`;
  if (myRoom) myRoom.room.state = "free";
  selectedRoom.state = "booked";
  myRoom = { room: selectedRoom, start, end: slot.end, size: groupSize };

  // Confirmation message
  $("summary").innerHTML = `
    <li>Room: ${selectedRoom.n} (Floor 2)</li>
    <li>Time: ${start} to ${slot.end} (${minutes(slot.end) - minutes(start)} min)</li>
    <li>Group size: ${groupSize}</li>
    <li>Student ID: ${id}</li>`;
  setHidden("roomModal", false);
});

$("roomDone").addEventListener("click", () => {
  setHidden("roomModal", true);
  selectedRoom = null;
  showScreen("menu");
});
