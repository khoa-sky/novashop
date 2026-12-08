window.NovaViews = window.NovaViews || {};

window.NovaViews.team = function (root) {
  root.innerHTML = `
    <div class="team-grid">
      ${NOVA_DATA.members.map(m => {
        const ms = NovaStore.memberStats(m.id);
        const cls = ms.pct === 100 ? "done" : ms.pct > 0 ? "wip" : "";
        return `
          <div class="panel" style="margin-bottom:0">
            <div class="member-head">
              <span class="member-name">${m.name}</span>
              <span class="prog-pct">${ms.done}/${ms.total} · ${ms.pct}%</span>
            </div>
            <div class="member-branch">${m.branch}</div>
            <div class="bar"><div class="bar-fill ${cls}" style="width:${ms.pct}%"></div></div>
            <div class="file-tags">
              ${m.files.map(f => `<span class="tag">${f}</span>`).join("")}
            </div>
          </div>`;
      }).join("")}
    </div>
  `;
};
