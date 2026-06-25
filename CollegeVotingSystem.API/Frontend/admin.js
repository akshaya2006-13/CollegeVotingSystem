
const API = "http://localhost:5015/api";

//
// ===============================
// 👤 SESSION CHECK (IMPORTANT)
// ===============================
//

const user = getUser();

if (!user || user.role !== "Admin") {
    alert("Access denied");
    window.location.href = "login.html";
}

//
// ===============================
// 🔐 AUTH HEADER HELPER
// ===============================
//

function authHeaders() {
    return {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${user.token}`
    };
}

//
// ===============================
// 📥 LOAD PENDING STUDENTS
// ===============================
//

async function loadPendingStudents() {

    const response = await fetch(`${API}/admin/pending-students`, {
        headers: authHeaders()
    });

    const students = await response.json();

    const container = document.getElementById("studentsList");
    container.innerHTML = "";

    students.forEach(s => {

        container.innerHTML += `
            <div class="card">
                <p><b>Name:</b> ${s.fullName}</p>
                <p><b>Email:</b> ${s.email}</p>
                <p><b>College ID:</b> ${s.collegeId}</p>

                <button onclick="approveStudent(${s.id})">Approve</button>
                <button onclick="rejectStudent(${s.id})">Reject</button>
            </div>
        `;
    });
}

//
// ===============================
// ✅ APPROVE STUDENT
// ===============================
//

async function approveStudent(id) {

    const response = await fetch(`${API}/admin/approve/${id}`, {
        method: "POST",
        headers: authHeaders()
    });

    alert(await response.text());
    loadPendingStudents();
}

//
// ===============================
// ❌ REJECT STUDENT
// ===============================
//

async function rejectStudent(id) {

    const response = await fetch(`${API}/admin/reject/${id}`, {
        method: "POST",
        headers: authHeaders()
    });

    alert(await response.text());
    loadPendingStudents();
}

//
// ===============================
// 🧑‍🎓 LOAD APPROVED CANDIDATES
// ===============================
//

async function loadCandidates() {

    const response = await fetch(`${API}/vote/candidates`, {
        headers: authHeaders()
    });

    const candidates = await response.json();

    const container = document.getElementById("candidateList");
    container.innerHTML = "";

    candidates.forEach(c => {

        container.innerHTML += `
            <div class="card">
                <p><b>Name:</b> ${c.fullName}</p>
                <p><b>College ID:</b> ${c.collegeId}</p>
            </div>
        `;
    });
}

//
// ===============================
// 📊 LOAD BASIC VOTE RESULTS
// ===============================
//

async function loadResults() {

    const response = await fetch(`${API}/admin/results`, {
        headers: authHeaders()
    });

    const results = await response.json();

    const container = document.getElementById("resultsList");
    container.innerHTML = "";

    results.forEach(r => {

        container.innerHTML += `
            <div class="card">
                <p><b>Candidate:</b> ${r.candidateName}</p>
                <p><b>Votes:</b> ${r.voteCount}</p>
            </div>
        `;
    });
}

//
// ===============================
// 🚀 INIT ADMIN DASHBOARD
// ===============================
//

function initAdminDashboard() {
    loadPendingStudents();
    loadCandidates();
    loadResults();
}