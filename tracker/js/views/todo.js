window.NovaViews = window.NovaViews || {};

window.NovaViews.todo = (function () {
  let statusFilter = "all";
  let ownerFilter = "ALL";

  function esc(str) {
    return str.replace(/[&<>"']/g, c => ({
      "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
    }[c]));
  }

  return function render(root, actions) {
    actions.innerHTML = `<button class="btn" id="btn-reset-todo">Đặt lại</button>`;
    actions.querySelector("#btn-reset-todo").onclick = () => {
      if (confirm("Khôi phục danh sách Todo mặc định?")) NovaStore.reset();
    };

    const all = NovaStore.getTodos();
    const list = all.filter(t => {
      if (statusFilter === "open" && t.done) return false;
      if (statusFilter === "done" && !t.done) return false;
      if (ownerFilter !== "ALL" && t.owner !== ownerFilter) return false;
      return true;
    });

    const owners = ["ALL", ...NOVA_DATA.members.map(m => m.id)];

    root.innerHTML = `
      <div class="panel">
        <form class="todo-form" id="todo-form">
          <input class="input" id="todo-input" placeholder="Thêm việc mới..." autocomplete="off" />
          <select class="select" id="todo-owner">
            ${NOVA_DATA.members.map(m => `<option value="${m.id}">${m.id}</option>`).join("")}
          </select>
          <button class="btn btn-primary" type="submit">Thêm</button>
        </form>

        <div class="filters">
          <button class="pill ${statusFilter === "all" ? "active" : ""}" data-st="all">Tất cả</button>
          <button class="pill ${statusFilter === "open" ? "active" : ""}" data-st="open">Chưa xong</button>
          <button class="pill ${statusFilter === "done" ? "active" : ""}" data-st="done">Xong</button>
          <span style="width:8px"></span>
          ${owners.map(o => `<button class="pill ${ownerFilter === o ? "active" : ""}" data-ow="${o}">${o === "ALL" ? "Cả nhóm" : o}</button>`).join("")}
        </div>

        <div class="todo-list">
          ${list.length ? list.map(t => `
            <div class="todo-item ${t.done ? "done" : ""}" data-id="${t.id}">
              <input class="todo-check" type="checkbox" ${t.done ? "checked" : ""} />
              <span class="todo-text">${esc(t.text)}</span>
              <span class="tag">${t.owner}</span>
              <button class="todo-del" title="Xóa">×</button>
            </div>`).join("") : `<div class="empty">Không có mục nào.</div>`}
        </div>
      </div>
    `;

    root.querySelector("#todo-form").onsubmit = e => {
      e.preventDefault();
      const inp = root.querySelector("#todo-input");
      const own = root.querySelector("#todo-owner");
      NovaStore.add(inp.value, own.value);
    };

    root.querySelectorAll("[data-st]").forEach(btn => {
      btn.onclick = () => { statusFilter = btn.dataset.st; render(root, actions); };
    });

    root.querySelectorAll("[data-ow]").forEach(btn => {
      btn.onclick = () => { ownerFilter = btn.dataset.ow; render(root, actions); };
    });

    root.querySelectorAll(".todo-item").forEach(row => {
      const id = row.dataset.id;
      row.querySelector(".todo-check").onchange = () => NovaStore.toggle(id);
      row.querySelector(".todo-del").onclick = () => NovaStore.remove(id);
    });
  };
})();
