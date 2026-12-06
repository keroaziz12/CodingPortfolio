// ============================================================
//  إعدادات الاتصال بالباك إند
//  - لو الفرونت متقدّم من نفس سيرفر الـ API: القيمة فاضية.
//  - لو الفرونت منفصل محلياً: بيستخدم localhost:5240 تلقائياً.
//  - تقدر تغيّرها من config.js بدون لمس الكود.
// ============================================================
const API_BASE = (() => {
  const configured = window.APP_CONFIG?.apiBase;
  if (configured) return configured.replace(/\/$/, "");

  const { protocol, hostname, port } = window.location;
  const isLocal = hostname === "localhost" || hostname === "127.0.0.1";

  if (protocol === "file:") return "http://localhost:5240";
  if (isLocal && port !== "5240") return "http://localhost:5240";
  return ""; // نفس الأصل: السيرفر بيقدّم الفرونت
})();

// مفتاح تخزين التوكن في المتصفح
const TOKEN_KEY = "codingPortfolioToken";

// ============================================================
//  ثوابت العرض (نفس قيم الـ enums في الباك إند)
// ============================================================
const STATUSES = ["Planning", "InProgress", "Completed", "OnHold"];
const STATUS_LABEL = {
  Planning: "تخطيط",
  InProgress: "قيد التنفيذ",
  Completed: "مكتمل",
  OnHold: "متوقف",
};

const PRIORITIES = ["Low", "Medium", "High"];
const PRIORITY_LABEL = {
  Low: "منخفضة",
  Medium: "متوسطة",
  High: "عالية",
};

// حالة التطبيق في الذاكرة
const state = {
  profile: null,
  projects: [],
  selectedProjectId: null,
};

// ============================================================
//  أدوات مساعدة
// ============================================================
const $ = (selector) => document.querySelector(selector);

const esc = (value) =>
  String(value ?? "").replace(/[&<>"']/g, (ch) => ({
    "&": "&amp;",
    "<": "&lt;",
    ">": "&gt;",
    '"': "&quot;",
    "'": "&#39;",
  }[ch]));

const show = (el) => el.classList.remove("hidden");
const hide = (el) => el.classList.add("hidden");

let toastTimer;
function toast(message, type = "info") {
  const el = $("#toast");
  el.textContent = message;
  el.className = `toast show ${type}`;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => (el.className = "toast"), 3500);
}

// ============================================================
//  التوكن
//  - بيتحفظ في localStorage تحت اسم: codingPortfolioToken
//  - بيتقرأ ويضاف في هيدر كل طلب محمي
// ============================================================
const getToken = () => localStorage.getItem(TOKEN_KEY);
const setToken = (token) => localStorage.setItem(TOKEN_KEY, token);
const clearToken = () => localStorage.removeItem(TOKEN_KEY);

// ============================================================
//  طبقة الاتصال بالـ API
// ============================================================
async function api(path, { method = "GET", body, auth = true } = {}) {
  const headers = { "Content-Type": "application/json" };

  const token = getToken();
  if (auth && token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const res = await fetch(`${API_BASE}${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  // لو التوكن انتهى أو غير صالح
  if (res.status === 401 && auth) {
    clearToken();
    showAuth();
    throw new Error("انتهت الجلسة، سجّل دخول تاني");
  }

  if (res.status === 204) return null;

  const data = await res.json().catch(() => null);

  if (!res.ok) {
    const message =
      data?.message ||
      data?.title ||
      (data?.errors ? Object.values(data.errors).flat().join(" ") : "") ||
      `حدث خطأ (${res.status})`;
    throw new Error(message);
  }

  return data;
}

// ============================================================
//  شاشة الدخول
// ============================================================
function showAuth() {
  hide($("#appView"));
  show($("#authView"));
  hide($("#userBox"));
}

function showApp() {
  hide($("#authView"));
  show($("#appView"));
  show($("#userBox"));
  loadDashboard().catch((err) => toast(err.message, "error"));
}

async function login(email, password) {
  const data = await api("/api/developers/login", {
    method: "POST",
    auth: false,
    body: { email, password },
  });
  setToken(data.token);
}

function bindTabs() {
  $("#tabLogin").onclick = () => {
    $("#tabLogin").classList.add("active");
    $("#tabRegister").classList.remove("active");
    show($("#loginForm"));
    hide($("#registerForm"));
  };

  $("#tabRegister").onclick = () => {
    $("#tabRegister").classList.add("active");
    $("#tabLogin").classList.remove("active");
    show($("#registerForm"));
    hide($("#loginForm"));
  };
}

function bindAuth() {
  $("#loginForm").onsubmit = async (event) => {
    event.preventDefault();
    try {
      await login($("#loginEmail").value.trim(), $("#loginPassword").value);
      toast("تم تسجيل الدخول", "success");
      showApp();
    } catch (err) {
      toast(err.message, "error");
    }
  };

  $("#registerForm").onsubmit = async (event) => {
    event.preventDefault();
    const name = $("#regName").value.trim();
    const email = $("#regEmail").value.trim();
    const password = $("#regPassword").value;

    try {
      await api("/api/developers/register", {
        method: "POST",
        auth: false,
        body: { name, email, password },
      });
      await login(email, password);
      toast("تم إنشاء الحساب وتسجيل الدخول", "success");
      showApp();
    } catch (err) {
      toast(err.message, "error");
    }
  };

  // استخدام توكن جاهز: بيحفظه في localStorage بعد ما يتأكد إنه صالح
  $("#tokenForm").onsubmit = async (event) => {
    event.preventDefault();
    const token = $("#tokenInput").value.trim();
    if (!token) {
      toast("الصق التوكن أولاً", "error");
      return;
    }

    setToken(token);
    try {
      await api("/api/developers/profile");
      toast("تم استخدام التوكن", "success");
      showApp();
    } catch (err) {
      clearToken();
      toast("التوكن غير صالح أو منتهي", "error");
    }
  };

  $("#logoutBtn").onclick = () => {
    clearToken();
    state.profile = null;
    state.projects = [];
    state.selectedProjectId = null;
    hide($("#tasksSection"));
    showAuth();
    toast("تم تسجيل الخروج");
  };
}

// ============================================================
//  لوحة التحكم
// ============================================================
async function loadDashboard() {
  const [profile, summary, projects] = await Promise.all([
    api("/api/developers/profile"),
    api("/api/portfolio/summary"),
    api("/api/projects"),
  ]);

  state.profile = profile;
  state.projects = projects;

  renderUser(profile);
  renderSummary(summary);
  renderProfile(profile);
  renderProjects();
}

function renderUser(profile) {
  const email = profile?.email ?? "";
  const source = (profile?.name || email || "?").trim();
  const initials = source
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part[0])
    .join("")
    .toUpperCase();

  $("#userEmail").textContent = email;
  $("#userAvatar").textContent = initials || "?";
}

function renderSummary(summary) {
  const percent = summary.totalTasks
    ? Math.round((summary.completedTasks / summary.totalTasks) * 100)
    : 0;

  $("#summary").innerHTML = `
    <div class="stat projects">
      <div class="stat-icon">📁</div>
      <strong>${summary.totalProjects}</strong>
      <span>مشاريع</span>
    </div>
    <div class="stat tasks">
      <div class="stat-icon">🗂️</div>
      <strong>${summary.totalTasks}</strong>
      <span>مهام</span>
    </div>
    <div class="stat success">
      <div class="stat-icon">✅</div>
      <strong>${summary.completedTasks}</strong>
      <span>مكتملة</span>
    </div>
    <div class="stat warn">
      <div class="stat-icon">⏳</div>
      <strong>${summary.remainingTasks}</strong>
      <span>متبقية</span>
    </div>
    <div class="progress-wrap">
      <div class="progress-label">
        <span>نسبة الإنجاز</span>
        <span>${percent}%</span>
      </div>
      <div class="progress">
        <div class="progress-bar" style="width:${percent}%"></div>
      </div>
    </div>
  `;
}

async function refreshSummary() {
  const summary = await api("/api/portfolio/summary");
  renderSummary(summary);
}

function renderProfile(profile) {
  $("#profileView").innerHTML = `
    <p><strong>${esc(profile.name)}</strong> — ${esc(profile.email)}</p>
    <p class="muted">${profile.bio ? esc(profile.bio) : "لا توجد نبذة بعد."}</p>
    ${
      profile.githubUrl
        ? `<p><a href="${esc(profile.githubUrl)}" target="_blank" rel="noreferrer">GitHub</a></p>`
        : ""
    }
    <p class="muted">عضو منذ ${new Date(profile.createdAt).toLocaleDateString("ar-EG")}</p>
  `;

  $("#profName").value = profile.name ?? "";
  $("#profBio").value = profile.bio ?? "";
  $("#profGithub").value = profile.githubUrl ?? "";
}

function bindProfile() {
  $("#editProfileBtn").onclick = () => {
    $("#profileForm").classList.toggle("hidden");
  };

  $("#profileForm").onsubmit = async (event) => {
    event.preventDefault();
    try {
      const updated = await api("/api/developers/profile", {
        method: "PUT",
        body: {
          name: $("#profName").value.trim(),
          bio: $("#profBio").value.trim() || null,
          githubUrl: $("#profGithub").value.trim() || null,
        },
      });

      state.profile = updated;
      renderUser(updated);
      renderProfile(updated);
      hide($("#profileForm"));
      toast("تم تحديث الملف الشخصي", "success");
    } catch (err) {
      toast(err.message, "error");
    }
  };
}

// ============================================================
//  المشاريع
// ============================================================
function fillSelect(select, values, labels, selected) {
  select.innerHTML = values
    .map(
      (value) =>
        `<option value="${value}" ${value === selected ? "selected" : ""}>${labels[value]}</option>`
    )
    .join("");
}

function renderProjects() {
  const container = $("#projectsList");

  if (!state.projects.length) {
    container.innerHTML =
      '<p class="muted">لا توجد مشاريع بعد. أضف أول مشروع من الفورم فوق.</p>';
    return;
  }

  container.innerHTML = state.projects.map(projectCard).join("");
}

function projectCard(project) {
  return `
    <article class="project status-${String(project.status).toLowerCase()}">
      <div class="project-head">
        <h3>${esc(project.title)}</h3>
        <span class="badge status-${project.status}">${STATUS_LABEL[project.status] ?? project.status}</span>
      </div>
      <p>${esc(project.description)}</p>
      ${project.technologies ? `<p class="muted">${esc(project.technologies)}</p>` : ""}
      <div class="links">
        ${project.githubUrl ? `<a href="${esc(project.githubUrl)}" target="_blank" rel="noreferrer">GitHub</a>` : ""}
        ${project.liveDemoUrl ? `<a href="${esc(project.liveDemoUrl)}" target="_blank" rel="noreferrer">Live Demo</a>` : ""}
      </div>
      <div class="project-actions">
        <select data-status="${project.projectId}" title="تغيير الحالة">
          ${STATUSES.map(
            (status) =>
              `<option value="${status}" ${status === project.status ? "selected" : ""}>${STATUS_LABEL[status]}</option>`
          ).join("")}
        </select>
        <button class="btn small" data-tasks="${project.projectId}" type="button">المهام</button>
        <button class="btn danger small" data-delete="${project.projectId}" type="button">حذف</button>
      </div>
    </article>
  `;
}

function bindProjects() {
  $("#projectForm").onsubmit = async (event) => {
    event.preventDefault();

    try {
      await api("/api/projects", {
        method: "POST",
        body: {
          title: $("#pTitle").value.trim(),
          description: $("#pDescription").value.trim(),
          technologies: $("#pTech").value.trim() || null,
          githubUrl: $("#pGithub").value.trim() || null,
          liveDemoUrl: $("#pDemo").value.trim() || null,
          status: $("#pStatus").value,
        },
      });

      event.target.reset();
      fillSelect($("#pStatus"), STATUSES, STATUS_LABEL, "Planning");

      await loadDashboard();
      toast("تم إضافة المشروع", "success");
    } catch (err) {
      toast(err.message, "error");
    }
  };

  $("#projectsList").addEventListener("click", async (event) => {
    const deleteBtn = event.target.closest("[data-delete]");
    if (deleteBtn) {
      const projectId = Number(deleteBtn.dataset.delete);
      if (!confirm("هل تريد حذف المشروع وكل مهامه؟")) return;

      try {
        await api(`/api/projects/${projectId}`, { method: "DELETE" });
        state.projects = state.projects.filter((p) => p.projectId !== projectId);

        if (state.selectedProjectId === projectId) {
          closeTasks();
        }

        renderProjects();
        await refreshSummary();
        toast("تم حذف المشروع", "success");
      } catch (err) {
        toast(err.message, "error");
      }
      return;
    }

    const tasksBtn = event.target.closest("[data-tasks]");
    if (tasksBtn) {
      openTasks(Number(tasksBtn.dataset.tasks));
    }
  });

  // تغيير حالة المشروع من الـ select
  $("#projectsList").addEventListener("change", async (event) => {
    const select = event.target.closest("[data-status]");
    if (!select) return;

    const projectId = Number(select.dataset.status);
    const project = state.projects.find((p) => p.projectId === projectId);
    if (!project) return;

    try {
      const updated = await api(`/api/projects/${projectId}`, {
        method: "PUT",
        body: {
          title: project.title,
          description: project.description,
          technologies: project.technologies,
          githubUrl: project.githubUrl,
          liveDemoUrl: project.liveDemoUrl,
          status: select.value,
        },
      });

      Object.assign(project, updated);
      renderProjects();
      toast("تم تحديث حالة المشروع", "success");
    } catch (err) {
      toast(err.message, "error");
      renderProjects();
    }
  });
}

// ============================================================
//  المهام
// ============================================================
async function openTasks(projectId) {
  const project = state.projects.find((p) => p.projectId === projectId);
  state.selectedProjectId = projectId;

  $("#tasksTitle").textContent = project ? `مهام: ${project.title}` : "المهام";
  show($("#tasksSection"));

  try {
    await loadTasks();
    $("#tasksSection").scrollIntoView({ behavior: "smooth", block: "start" });
  } catch (err) {
    toast(err.message, "error");
  }
}

function closeTasks() {
  state.selectedProjectId = null;
  hide($("#tasksSection"));
}

async function loadTasks() {
  if (!state.selectedProjectId) return;

  const tasks = await api(`/api/projects/${state.selectedProjectId}/tasks`);
  const container = $("#tasksList");

  if (!tasks.length) {
    container.innerHTML = '<p class="muted">لا توجد مهام لهذا المشروع بعد.</p>';
    return;
  }

  container.innerHTML = tasks.map(taskRow).join("");
}

function taskRow(task) {
  return `
    <div class="task ${task.isCompleted ? "done" : ""}">
      <label>
        <input type="checkbox" ${task.isCompleted ? "checked" : ""} data-toggle="${task.taskId}" />
        <span>${esc(task.title)}</span>
      </label>
      <div class="task-meta">
        <span class="badge prio-${task.priority}">${PRIORITY_LABEL[task.priority] ?? task.priority}</span>
        ${task.dueDate ? `<span class="muted">${new Date(task.dueDate).toLocaleDateString("ar-EG")}</span>` : ""}
        <button class="btn danger small" data-delete-task="${task.taskId}" type="button">حذف</button>
      </div>
    </div>
  `;
}

function bindTasks() {
  $("#closeTasks").onclick = closeTasks;

  $("#taskForm").onsubmit = async (event) => {
    event.preventDefault();
    if (!state.selectedProjectId) return;

    try {
      await api(`/api/projects/${state.selectedProjectId}/tasks`, {
        method: "POST",
        body: {
          title: $("#tTitle").value.trim(),
          priority: $("#tPriority").value,
          dueDate: $("#tDue").value
            ? new Date($("#tDue").value).toISOString()
            : null,
        },
      });

      $("#tTitle").value = "";
      $("#tDue").value = "";

      await loadTasks();
      await refreshSummary();
      toast("تم إضافة المهمة", "success");
    } catch (err) {
      toast(err.message, "error");
    }
  };

  $("#tasksList").addEventListener("change", async (event) => {
    const checkbox = event.target.closest("[data-toggle]");
    if (!checkbox) return;

    try {
      await api(`/api/tasks/${checkbox.dataset.toggle}/toggle`, { method: "PUT" });
      await loadTasks();
      await refreshSummary();
    } catch (err) {
      toast(err.message, "error");
    }
  });

  $("#tasksList").addEventListener("click", async (event) => {
    const deleteBtn = event.target.closest("[data-delete-task]");
    if (!deleteBtn) return;
    if (!confirm("حذف المهمة؟")) return;

    try {
      await api(`/api/tasks/${deleteBtn.dataset.deleteTask}`, { method: "DELETE" });
      await loadTasks();
      await refreshSummary();
      toast("تم حذف المهمة", "success");
    } catch (err) {
      toast(err.message, "error");
    }
  });
}

// ============================================================
//  التشغيل
// ============================================================
function init() {
  fillSelect($("#pStatus"), STATUSES, STATUS_LABEL, "Planning");
  fillSelect($("#tPriority"), PRIORITIES, PRIORITY_LABEL, "Medium");

  bindTabs();
  bindAuth();
  bindProfile();
  bindProjects();
  bindTasks();

  // لو فيه توكن محفوظ من قبل، ادخل على طول
  if (getToken()) {
    showApp();
  } else {
    showAuth();
  }
}

init();
