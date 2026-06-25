//
// ===============================
// 🔐 AUTH GUARD (CORE FILE)
// ===============================
//

// Get user from localStorage (comes from script.js)
function getUser() {
    return JSON.parse(localStorage.getItem("user"));
}

// Check if logged in
function requireLogin() {
    const user = getUser();

    if (!user) {
        alert("Please login first");
        window.location.href = "login.html";
        return null;
    }

    return user;
}

// Role check
function requireRole(role) {
    const user = getUser();

    if (!user) {
        alert("Please login first");
        window.location.href = "login.html";
        return null;
    }

    if (user.role !== role) {
        alert("Access denied");

        // smart redirect
        if (user.role === "Admin") {
            window.location.href = "admin-dashboard.html";
        } else if (user.role === "Student") {
            window.location.href = "student-dashboard.html";
        } else {
            window.location.href = "login.html";
        }

        return null;
    }

    return user;
}

// Auto redirect if already logged in (login page use)
function redirectIfLoggedIn() {
    const user = getUser();

    if (!user) return;

    if (user.role === "Admin") {
        window.location.href = "admin-dashboard.html";
    } else if (user.role === "Student") {
        window.location.href = "student-dashboard.html";
    }
}

// Logout
function logout() {
    localStorage.removeItem("user");
    window.location.href = "login.html";
}