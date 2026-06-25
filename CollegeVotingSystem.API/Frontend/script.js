
const API = "http://localhost:5015/api";

//
// ===============================
// 👤 USER SESSION MANAGEMENT
// ===============================
//

function saveUser(user) {
    localStorage.setItem("user", JSON.stringify(user));
}

function getUser() {
    return JSON.parse(localStorage.getItem("user"));
}

function getToken() {
    const user = getUser();
    return user ? user.token : null;
}

function logout() {
    localStorage.clear();
    window.location.href = "login.html";
}

//
// ===============================
// 🔐 REGISTER
// ===============================
//

async function registerUser(data) {
    const response = await fetch(`${API}/auth/register`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(data)
    });

    return await response.text();
}

//
// ===============================
// 🔐 LOGIN (CORE FUNCTION)
// ===============================
//

async function login() {

    const response = await fetch(`${API}/auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            email: email.value,
            password: password.value
        })
    });

    if (!response.ok) {
        alert("Invalid credentials");
        return;
    }

    const user = await response.json();

    // Save session
    saveUser(user);

    // ===========================
    // 🚀 ROLE BASED REDIRECT
    // ===========================

    if (user.role === "Admin") {
        window.location.href = "admin-dashboard.html";
    }
    else if (user.role === "Student") {
        window.location.href = "student-dashboard.html";
    }
    else {
        alert("Unknown role");
    }
}

//
// ===============================
// 🔐 LOGIN WRAPPER (optional)
// ===============================
//

async function loginUser(data) {
    const response = await fetch(`${API}/auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(data)
    });

    if (!response.ok) {
        throw new Error("Login failed");
    }

    const user = await response.json();
    saveUser(user);

    return user;
}

//
// ===============================
// 🔐 AUTH FETCH (JWT PROTECTED API)
// ===============================
//

async function authFetch(url, options = {}) {

    const token = getToken();

    return fetch(url, {
        ...options,
        headers: {
            "Content-Type": "application/json",
            ...(options.headers || {}),
            Authorization: token ? `Bearer ${token}` : ""
        }
    });
}

//
// ===============================
// 🧾 REGISTER FORMAT (REFERENCE)
// ===============================
//
// body: JSON.stringify({
//     fullName: fullName.value,
//     email: email.value,
//     mobile: mobile.value,
//     collegeId: collegeId.value,
//     password: password.value,
//     role: role.value
// })
//
//
// ===============================
// 🔐 PAGE PROTECTION GUARD
// ===============================
//

function requireLogin() {
    const user = getUser();

    if (!user) {
        window.location.href = "login.html";
    }

    return user;
}

function requireRole(role) {
    const user = getUser();

    if (!user) {
        window.location.href = "login.html";
        return null;
    }

    if (user.role !== role) {
        alert("Access denied");
        window.location.href = "login.html";
        return null;
    }

    return user;
}