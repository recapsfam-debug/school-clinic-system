const $ = (selector) => document.querySelector(selector);

let patients = [];
let medicines = [];
let dashboard = null;
let editingPatientId = null;

const today = new Date(Date.now() - new Date().getTimezoneOffset() * 60000).toISOString().slice(0, 10);
const escapeHtml = (value) => String(value ?? "").replace(/[&<>"']/g, (character) => ({
  "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
}[character]));

async function api(url, options = {}) {
  const response = await fetch(url, {
    credentials: "same-origin",
    headers: { "Content-Type": "application/json", ...(options.headers || {}) },
    ...options
  });
  if (response.status === 401) {
    showLogin();
    const error = new Error("Session expired.");
    error.status = response.status;
    throw error;
  }
  if (!response.ok) {
    let message = "The request could not be completed.";
    try {
      const body = await response.json();
      message = body.error || body.detail || body.title || message;
    } catch {}
    const error = new Error(message);
    error.status = response.status;
    throw error;
  }
  if (response.status === 204) return null;
  return response.json();
}

function showLogin() {
  document.querySelector(".shell").hidden = true;
  $("#loginScreen").classList.add("active");
  $("#loginScreen").setAttribute("aria-hidden", "false");
  $("#loginUsername").value = "";
  $("#loginPassword").value = "";
  $("#loginError").textContent = "";
}

function showWorkspace() {
  $("#loginScreen").classList.remove("active");
  $("#loginScreen").setAttribute("aria-hidden", "true");
  document.querySelector(".shell").hidden = false;
}

function showPage(id) {
  document.querySelectorAll(".page").forEach((page) => page.classList.toggle("active", page.id === id));
  document.querySelectorAll("[data-page]").forEach((button) => button.classList.toggle("active", button.dataset.page === id));
  window.scrollTo({ top: 0, behavior: "smooth" });
}

function dateText(value) {
  return value
    ? new Intl.DateTimeFormat("en", { month: "short", day: "numeric", year: "numeric" })
      .format(new Date(`${String(value).slice(0, 10)}T12:00:00`))
    : "";
}

function renderDashboard() {
  if (!dashboard) return;
  const low = medicines.filter((medicine) => medicine.stock <= 5);
  $("#todayCount").textContent = dashboard.todayCount;
  $("#recordCount").textContent = dashboard.totalCount;
  $("#medicineCount").innerHTML = `${medicines.length} <small>items</small>`;
  $("#lowStockText").textContent = low.length ? `${low.length} low-stock items` : "";

  $("#lowStock").innerHTML = low.length
    ? low.slice(0, 5).map((medicine) =>
      `<div class="stock-line"><span>${escapeHtml(medicine.name)}</span><strong>${medicine.stock} in stock</strong></div>`
    ).join("")
    : '<div class="stock-line"><span>All medicines</span><strong>In stock</strong></div>';

  const recent = [...patients].sort((a, b) =>
    `${String(b.visitDate).slice(0, 10)}${b.visitTime}`
      .localeCompare(`${String(a.visitDate).slice(0, 10)}${a.visitTime}`)
  ).slice(0, 5);
  $("#recentRows").innerHTML = recent.length
    ? recent.map((patient) => `
      <tr>
        <td><span class="person">${escapeHtml(patient.patientName)}</span><span class="muted">Age ${patient.age}</span></td>
        <td>${escapeHtml(patient.chiefComplaint)}</td>
        <td>${escapeHtml(patient.visitTime)}</td>
        <td>${escapeHtml(patient.attendedBy)}</td>
        <td><button class="link-button" data-edit="${patient.id}">Edit</button></td>
      </tr>`).join("")
    : '<tr><td colspan="5" class="empty">No patient visits recorded.</td></tr>';
}

function renderPatients() {
  const search = $("#search").value.trim().toLowerCase();
  const filtered = patients.filter((patient) =>
    [patient.patientName, patient.courseOrPosition, patient.chiefComplaint].some((value) =>
      String(value || "").toLowerCase().includes(search)
    )
  );
  $("#recordFilterCount").textContent = `${filtered.length} records`;
  $("#patientRows").innerHTML = filtered.length
    ? filtered.map((patient) => `
      <tr>
        <td><span class="person">${escapeHtml(patient.patientName)}</span><span class="muted">Age ${patient.age}</span></td>
        <td>${escapeHtml(patient.courseOrPosition || "—")}</td>
        <td>${dateText(patient.visitDate)}</td>
        <td>${escapeHtml(patient.chiefComplaint)}</td>
        <td>${escapeHtml(patient.medicineOrTreatment || "None")}</td>
        <td>${escapeHtml(patient.attendedBy)}</td>
        <td>
          <button class="link-button" data-edit="${patient.id}">Edit</button>
          <button class="link-button delete-link" data-delete="${patient.id}">Delete</button>
        </td>
      </tr>`).join("")
    : '<tr><td colspan="7" class="empty">No matching patient records.</td></tr>';
}

function renderMedicines(preservedValues = {}) {
  const low = medicines.filter((medicine) => medicine.stock <= 5);
  $("#typeCount").textContent = medicines.length;
  $("#unitCount").textContent = medicines.reduce((sum, medicine) => sum + medicine.stock, 0);
  $("#lowCount").textContent = low.length;
  $("#medicineRows").innerHTML = medicines.length
    ? medicines.map((medicine) => `
      <tr>
        <td><span class="person">${escapeHtml(medicine.name)}</span></td>
        <td><strong>${medicine.stock}</strong> <span class="muted" style="display:inline">units</span></td>
        <td><span class="stock-state ${medicine.stock <= 5 ? "low" : ""}">${medicine.stock <= 5 ? "Restock" : "In stock"}</span></td>
        <td>
          <form class="restock" data-stock="${escapeHtml(medicine.name)}">
            <input type="number" min="0" value="${escapeHtml(preservedValues[medicine.name] ?? "10")}" required
              aria-label="Restock amount for ${escapeHtml(medicine.name)}">
            <button type="submit">+ Add</button>
          </form>
        </td>
      </tr>`).join("")
    : '<tr><td colspan="4" class="empty">No medicines in inventory.</td></tr>';
  $("#medicineSelect").innerHTML = '<option value="">None</option>' +
    medicines.map((medicine) => `<option value="${escapeHtml(medicine.name)}">${escapeHtml(medicine.name)}</option>`).join("");
}

function renderReports() {
  const date = $("#reportDate").value || today;
  const day = [...patients]
    .filter((patient) => String(patient.visitDate).slice(0, 10) === date)
    .sort((a, b) => a.visitTime.localeCompare(b.visitTime));
  $("#reportCount").textContent = day.length;
  $("#reportRows").innerHTML = day.length
    ? day.map((patient) => `
      <tr>
        <td>${escapeHtml(patient.visitTime)}</td>
        <td><span class="person">${escapeHtml(patient.patientName)}</span><span class="muted">Age ${patient.age}</span></td>
        <td>${escapeHtml(patient.courseOrPosition || "—")}</td>
        <td>${escapeHtml(patient.chiefComplaint)}</td>
        <td>${escapeHtml(patient.medicineOrTreatment || "None")}</td>
        <td>${escapeHtml(patient.attendedBy)}</td>
      </tr>`).join("")
    : '<tr><td colspan="6" class="empty">No visits for this date.</td></tr>';
}

async function loadAll() {
  [dashboard, patients, medicines] = await Promise.all([
    api(`/api/dashboard?date=${today}`),
    api("/api/patients"),
    api("/api/medicines")
  ]);
  $("#dateEyebrow").textContent = new Intl.DateTimeFormat("en", {
    weekday: "long", month: "long", day: "numeric", year: "numeric"
  }).format(new Date()).toUpperCase();
  $("#reportDate").value = today;
  renderDashboard();
  renderPatients();
  renderMedicines();
  renderReports();
}

async function logout() {
  try {
    await api("/api/logout", { method: "POST", body: "{}" });
    showLogin();
  } catch (error) {
    if (error.status === 401) return;
    alert(`Could not confirm logout: ${error.message}`);
  }
}

document.querySelectorAll("[data-page]").forEach((button) =>
  button.addEventListener("click", () => showPage(button.dataset.page))
);
document.querySelectorAll("[data-jump]").forEach((button) =>
  button.addEventListener("click", () => showPage(button.dataset.jump))
);
$("#logout").addEventListener("click", logout);
$("#mobileLogout").addEventListener("click", logout);

$("#loginForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  $("#loginError").textContent = "";
  try {
    await api("/api/login", {
      method: "POST",
      body: JSON.stringify({
        username: $("#loginUsername").value.trim(),
        password: $("#loginPassword").value
      })
    });
    await loadAll();
    showWorkspace();
  } catch (error) {
    $("#loginError").textContent = error.message;
  }
});

function openVisitDialog(patient = null) {
  editingPatientId = patient?.id ?? null;
  const form = $("#visitForm");
  form.reset();
  $("#visitDialog h2").textContent = patient ? "Edit patient visit" : "New patient visit";
  $("#visitForm .dialog-actions .primary").textContent = patient ? "Save changes" : "Save visit";
  if (patient) {
    form.elements.name.value = patient.patientName;
    form.elements.age.value = patient.age;
    form.elements.course.value = patient.courseOrPosition || "";
    form.elements.date.value = String(patient.visitDate).slice(0, 10);
    form.elements.time.value = patient.visitTime;
    form.elements.complaint.value = patient.chiefComplaint;
    form.elements.medicine.value = patient.medicineOrTreatment || "";
    form.elements.attended.value = patient.attendedBy;
  } else {
    form.elements.date.value = today;
    const now = new Date();
    form.elements.time.value = `${String(now.getHours()).padStart(2, "0")}:${String(now.getMinutes()).padStart(2, "0")}`;
    form.elements.attended.value = "Clinic Admin";
  }
  $("#patientError").textContent = "";
  $("#visitDialog").showModal();
}

document.querySelectorAll("[data-add-patient]").forEach((button) =>
  button.addEventListener("click", () => openVisitDialog())
);
$("#closeDialog").addEventListener("click", () => $("#visitDialog").close());
$("#cancelDialog").addEventListener("click", () => $("#visitDialog").close());

$("#visitForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const form = event.currentTarget;
  const patient = {
    id: editingPatientId || 0,
    patientName: form.elements.name.value.trim(),
    age: Number(form.elements.age.value),
    courseOrPosition: form.elements.course.value.trim(),
    visitDate: `${form.elements.date.value}T00:00:00`,
    visitTime: form.elements.time.value,
    chiefComplaint: form.elements.complaint.value.trim(),
    medicineOrTreatment: form.elements.medicine.value,
    remarks: "",
    attendedBy: form.elements.attended.value.trim()
  };
  $("#patientError").textContent = "";
  try {
    if (editingPatientId) {
      await api(`/api/patients/${editingPatientId}`, { method: "PUT", body: JSON.stringify(patient) });
    } else {
      await api("/api/patients", { method: "POST", body: JSON.stringify(patient) });
    }
    $("#visitDialog").close();
    await loadAll();
  } catch (error) {
    $("#patientError").textContent = error.message;
  }
});

document.addEventListener("click", (event) => {
  const editButton = event.target.closest("[data-edit]");
  if (editButton) {
    const patient = patients.find((item) => item.id === Number(editButton.dataset.edit));
    if (patient) openVisitDialog(patient);
  }
  const deleteButton = event.target.closest("[data-delete]");
  if (deleteButton) {
    const patient = patients.find((item) => item.id === Number(deleteButton.dataset.delete));
    if (patient && confirm(`Delete the record for ${patient.patientName}?`)) {
      api(`/api/patients/${patient.id}`, { method: "DELETE" }).then(loadAll).catch((error) => alert(error.message));
    }
  }
});

$("#search").addEventListener("input", renderPatients);
$("#reportDate").addEventListener("change", renderReports);
$("#todayButton").addEventListener("click", () => {
  $("#reportDate").value = today;
  renderReports();
});
$("#printReport").addEventListener("click", () => window.print());

$("#medicineRows").addEventListener("submit", async (event) => {
  const form = event.target.closest("form.restock");
  if (!form) return;
  event.preventDefault();
  const input = form.querySelector("input");
  const rawAmount = input.value.trim();
  if (rawAmount === "") {
    input.reportValidity();
    return;
  }
  const amount = Number(rawAmount);
  if (!Number.isInteger(amount) || amount < 0) {
    input.reportValidity();
    return;
  }
  const medicineName = form.dataset.stock;
  try {
    await api(`/api/medicines/${encodeURIComponent(medicineName)}/stock`, {
      method: "POST",
      body: JSON.stringify({ quantity: amount })
    });
    await loadAll();
    renderMedicines({ [medicineName]: String(amount) });
  } catch (error) {
    alert(error.message);
  }
});

$("#addMedicine").addEventListener("click", () => {
  $("#medicineForm").reset();
  $("#medicineForm").elements.stock.value = "0";
  $("#medicineError").textContent = "";
  $("#medicineDialog").showModal();
});
$("#closeMedicineDialog").addEventListener("click", () => $("#medicineDialog").close());
$("#cancelMedicineDialog").addEventListener("click", () => $("#medicineDialog").close());
$("#medicineForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const form = event.currentTarget;
  $("#medicineError").textContent = "";
  try {
    await api("/api/medicines", {
      method: "POST",
      body: JSON.stringify({
        name: form.elements.name.value.trim(),
        stock: Number(form.elements.stock.value)
      })
    });
    $("#medicineDialog").close();
    await loadAll();
  } catch (error) {
    $("#medicineError").textContent = error.message;
  }
});

(async () => {
  try {
    await api("/api/session");
    await loadAll();
    showWorkspace();
  } catch (error) {
    showLogin();
    if (error.status !== 401) {
      $("#loginError").textContent = `Could not load clinic data: ${error.message}`;
    }
  }
})();
