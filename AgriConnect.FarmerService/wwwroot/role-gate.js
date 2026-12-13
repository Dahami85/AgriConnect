const ROLE_CONFIG = {
    Farmer: { Label: "Farmer", page: "farmers.html", requiresAuth: false },
    Supplier: { Label: "Supplier", page: "supplier.html", requiresAuth: false },
    Officer: { Label: "Agriculture Officer", page: "officer.html", requiresAuth: true },
    Admin: { Label: "Administration", page: "admin.html", requiresAuth: true }
};

const ROLE_CREDENTIALS = {
    Officer: { username: "officer1", password: "123" },
    Admin: { username: "admin1", password: "123" }
};

function getActiveRole() {
    return sessionStorage.getItem("activeRole");
}

function isRoleAuthenticated(role) {
    if (!ROLE_CONFIG[role] || !ROLE_CONFIG[role].requiresAuth) {
        return true;
    }
    return sessionStorage.getItem("authRole") === role;
}

function attemptRoleLogin(role, username, password) {
    const creds = ROLE_CREDENTIALS[role];
    if (!creds) return false;

    const cleanUser = (username || "").trim();
    const cleanPass = (password || "").trim();

    if (cleanUser === creds.username && cleanPass === creds.password) {
        sessionStorage.setItem("activeRole", role);
        sessionStorage.setItem("authRole", role);
        return true;
    }
    return false;
}

function selectRole(role) {
    const cfg = ROLE_CONFIG[role];
    if (!cfg) return;

    sessionStorage.setItem("activeRole", role);
    if (!cfg.requiresAuth) {
        sessionStorage.removeItem("authRole");
        window.location.href = cfg.page;
    } else {
        window.location.href = "login.html";
    }
}

function clearRoleSession() {
    sessionStorage.removeItem("activeRole");
    sessionStorage.removeItem("authRole");
    window.location.href = "login.html";
}

function renderRoleSwitcher() {
    const container = document.getElementById("role-switcher");
    if (!container) return;

    const currentRole = getActiveRole() || "None";
    const authedRole = sessionStorage.getItem("authRole");

    const buttonsHtml = Object.entries(ROLE_CONFIG)
        .map(function (entry) {
            const roleKey = entry[0];
            const cfg = entry[1];
            const isCurrent = currentRole === roleKey;
            const lockTag = cfg.requiresAuth ? " [Auth]" : "";
            const bg = isCurrent ? "#1b5e20" : "#ffffff";
            const fg = isCurrent ? "#ffffff" : "#1f2933";
            return (
                '<button type="button" onclick="selectRole(\'' +
                roleKey +
                '\')" style="margin-right:6px;padding:6px 10px;border-radius:4px;border:1px solid #cbd2d9;background:' +
                bg +
                ";color:" +
                fg +
                ';cursor:pointer;">' +
                cfg.Label +
                lockTag +
                "</button>"
            );
        })
        .join("");

    const statusText = authedRole ? currentRole + " (Authenticated)" : currentRole;

    container.innerHTML =
        '<div style="background:#eef2f6;border-bottom:1px solid #cbd2d9;padding:10px 16px;display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:8px;">' +
        '<div><strong>Active Role:</strong> <span id="active-role-label">' +
        statusText +
        "</span></div>" +
        "<div>" +
        buttonsHtml +
        '<button type="button" onclick="clearRoleSession()" style="padding:6px 10px;border-radius:4px;border:1px solid #bd9e2c;background:#fff8db;color:#1f2933;cursor:pointer;">Clear Role</button>' +
        "</div>" +
        "</div>";
}

function showAccessDenied(requiredRole) {
    const pageContent = document.getElementById("page-content");
    if (pageContent) {
        pageContent.style.display = "none";
    }

    let deniedBox = document.getElementById("access-denied-box");
    if (!deniedBox) {
        deniedBox = document.createElement("div");
        deniedBox.id = "access-denied-box";
        document.body.appendChild(deniedBox);
    }

    const label =
        (ROLE_CONFIG[requiredRole] && ROLE_CONFIG[requiredRole].Label) || requiredRole;

    deniedBox.style.cssText =
        "max-width:520px;margin:60px auto;padding:24px;background:#fff5f5;border:1px solid #feb2b2;border-radius:8px;font-family:Arial,sans-serif;";

    deniedBox.innerHTML =
        '<h2 style="margin:0 0 10px 0;color:#c53030;">Access Denied</h2>' +
        '<p style="margin:0 0 18px 0;line-height:1.5;">This page requires the <strong>' +
        label +
        '</strong> role. Please switch roles or sign in with valid credentials.</p>' +
        '<button type="button" onclick="window.location.href=\'login.html\'" style="padding:8px 14px;border-radius:4px;border:none;background:#c53030;color:#ffffff;cursor:pointer;">Go to Role Portal</button>';
}

function enforceRoleAccess(requiredRole) {
    renderRoleSwitcher();

    const cfg = ROLE_CONFIG[requiredRole];
    if (!cfg) return;

    const currentRole = getActiveRole();
    const hasRole = currentRole === requiredRole;
    const isAuthed = isRoleAuthenticated(requiredRole);

    if (!hasRole || !isAuthed) {
        showAccessDenied(requiredRole);
        return;
    }

    const pageContent = document.getElementById("page-content");
    if (pageContent) {
        pageContent.style.display = "";
    }
}

document.addEventListener("DOMContentLoaded", function () {
    renderRoleSwitcher();
});