(function () {
  const TITLES = {
    overview: "Tổng quan",
    todo: "Todo",
    team: "Nhóm",
    graph: "Graphify"
  };

  let activeTab = (location.hash || "#overview").replace("#", "");
  if (!TITLES[activeTab]) activeTab = "overview";

  const root = document.getElementById("view-root");
  const titleEl = document.getElementById("page-title");
  const actionsEl = document.getElementById("topbar-actions");
  const nav = document.getElementById("sidebar-nav");

  function updateSidebar() {
    const s = NovaStore.stats();
    document.getElementById("sidebar-pct").textContent = s.pct + "%";
    document.getElementById("sidebar-bar").style.width = s.pct + "%";
    document.getElementById("sidebar-meta").textContent = `${s.done}/${s.total} xong`;
    document.getElementById("todo-badge").textContent = s.left;

    nav.querySelectorAll(".nav-item").forEach(btn => {
      btn.classList.toggle("active", btn.dataset.tab === activeTab);
    });
  }

  function render() {
    updateSidebar();
    titleEl.textContent = TITLES[activeTab];
    actionsEl.innerHTML = "";
    root.classList.toggle("full", activeTab === "graph");

    const view = window.NovaViews[activeTab];
    if (view) view(root, actionsEl);
  }

  nav.addEventListener("click", e => {
    const btn = e.target.closest(".nav-item");
    if (!btn) return;
    activeTab = btn.dataset.tab;
    history.replaceState(null, "", "#" + activeTab);
    render();
  });

  NovaStore.subscribe(render);
  render();
})();
