// ---------- Helpers ----------
const $ = (id) => document.getElementById(id);
const setHidden = (id, hidden) => $(id).classList.toggle("hidden", hidden);

let studentId = ""; // saved when an account is created, prefilled in the room form
let mySeat = null;  // the seat this user has booked
let myRoom = null;  // { room, start, end, size } for the room this user has booked
let cancelling = ""; // "seat" or "room" while the cancel pop-up is open
let currentScreen = "signin"; // used by the Help button

// Shows one screen. Progress circles: Seat Finder has 2 steps, Room Booking has 3.
const flowSteps = { filter: [1, 2], seats: [2, 2], rooms: [1, 3], slots: [2, 3], details: [3, 3] };

function showScreen(name) {
  currentScreen = name;
  document.querySelectorAll(".screen").forEach((s) => s.classList.toggle("show", s.id === "screen-" + name));
  $("menuStatus").textContent = "";
  setHidden("menuBtn", name === "signin" || name === "menu");
  if (name === "menu") renderBookings();
  const [step, total] = flowSteps[name] || [0, 0];
  setHidden("progress", !step);
  setHidden("progressText", !step);
  $("progressText").textContent = `Step ${step} of ${total}`;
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
    !email.includes("@") || !email.includes(".") ? "Email needs @ and a dot. Check it and try again."
    : creating && !/^\d{12}$/.test($("regId").value.trim()) ? "Student ID must be 12 digits. Check it and try again."
    : !$("password").value ? "Password is empty. Type your password and try again."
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

// ---------- Sign out and Help ----------
$("signOut").addEventListener("click", () => {
  $("password").value = "";
  $("showPw").checked = false;
  $("password").type = "password";
  $("signinError").textContent = "";
  showScreen("signin");
});

const helpTips = {
  signin: "Type your email and password, then tap Get Started. New here? Tap Create account.",
  menu: "Choose Seat Finder or Discussion Room Booking. Your bookings show here, and you can cancel them.",
  filter: "Pick the filters you want, or leave No preference. Then tap Show seats.",
  seats: "Tap a green seat to book it. Orange and red seats cannot be chosen.",
  rooms: "Tap a free room to choose it. Next you pick a time.",
  slots: "Tap a time. Next you type your details.",
  details: "Type your 12-digit student ID and choose your group size. Then tap Confirm booking.",
};

$("helpBtn").addEventListener("click", () => {
  $("helpText").textContent = helpTips[currentScreen];
  setHidden("helpModal", false);
});
$("helpClose").addEventListener("click", () => setHidden("helpModal", true));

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
  $("menuStatus").textContent = cancelling === "seat" ? "Seat booking cancelled." : "Room booking cancelled.";
});

// ---------- Seat Finder data ----------
// Simulated data (no backend): 19 seats in total, same zones and power rules as the VB project.
const silentFloors = ["Floor 2", "Floor 3"]; // Floor 1 and Panas are talking zones
const zones = ["Floor 1", "Panas", "Floor 2", "Floor 3"];
const zoneName = { Panas: "Panas Cafe" };

// [floor, kind, number, hasPower, state]
const seats = [
  ["Floor 1", "Desk", 1, true, "free"], ["Floor 1", "Desk", 2, true, "taken"], ["Floor 1", "Desk", 3, true, "booked"],
  ["Floor 1", "Table", 1, false, "free"], ["Floor 1", "Table", 2, false, "taken"], ["Floor 1", "Sofa", 1, false, "free"],
  ["Panas", "Table", 1, true, "free"], ["Panas", "Table", 2, true, "taken"], ["Panas", "Table", 3, false, "free"],
  ["Panas", "Chair", 1, false, "booked"], ["Panas", "Chair", 2, false, "free"],
  ["Floor 2", "Desk", 1, true, "free"], ["Floor 2", "Desk", 2, true, "taken"], ["Floor 2", "Desk", 3, true, "free"],
  ["Floor 2", "Table", 1, false, "booked"],
  ["Floor 3", "Desk", 1, true, "taken"], ["Floor 3", "Desk", 2, true, "free"], ["Floor 3", "Desk", 3, true, "free"],
  ["Floor 3", "Table", 1, false, "free"],
].map(([floor, kind, number, power, state], id) => ({ id, floor, kind, number, power, state }));

let pendingSeat = null;

function floorAllowed(floor) {
  const noise = $("noise").value;
  return noise === "" || (noise === "Silent") === silentFloors.includes(floor);
}

// Seats (any status) that match all three filters
function matchingSeats() {
  const power = $("power").value;
  const zone = $("zone").value;
  return seats.filter((s) =>
    floorAllowed(s.floor) && (!zone || s.floor === zone) &&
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
    noise === "Silent" ? "Silent zones: Floor 2 and Floor 3 only."
    : noise === "Talking" ? "Talking zones: Floor 1 and Panas Cafe only."
    : "";
});

$("showSeats").addEventListener("click", () => {
  $("seatStatus").textContent = "";
  $("filterSummary").textContent = [
    $("noise").selectedOptions[0].text, $("power").selectedOptions[0].text, $("zone").selectedOptions[0].text,
  ].join(" \u00B7 ");
  showScreen("seats");
  renderSeatScreen();
});

// ---------- Seat Finder page 2: Seat map ----------
function seatButton(s) {
  const state = s.state[0].toUpperCase() + s.state.slice(1);
  return `<button class="seat ${s.state}" data-id="${s.id}" ${s.state === "free" ? "" : "disabled"}
      aria-label="${s.kind} ${s.number}, ${s.state}, ${s.power ? "has power" : "no power"}">
      <span class="card-name">${s.kind} ${s.number}</span>
      <span class="card-info">${state}</span>
      <span class="card-info">${s.power ? "Power" : "No power"}</span>
    </button>`;
}

function renderSeatScreen() {
  const list = matchingSeats();
  const free = list.filter((s) => s.state === "free").length;
  $("seatCounter").innerHTML = `<strong>${free}</strong> free seat${free === 1 ? "" : "s"}`;
  $("seatMap").innerHTML = list.length
    ? zones.filter((z) => list.some((s) => s.floor === z)).map((z) => `
        <h2 class="zone-title">${zoneName[z] || z} \u00B7 ${silentFloors.includes(z) ? "Silent" : "Talking"} zone</h2>
        <div class="seat-grid">${list.filter((s) => s.floor === z).map(seatButton).join("")}</div>`).join("")
    : `<p>No seats match your filters. Tap "Change filters" to try again.</p>`;
}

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
    $("formError").textContent = "Student ID must be 12 digits. Check it and try again.";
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
