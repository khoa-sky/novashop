window.NovaViews = window.NovaViews || {};

window.NovaViews.overview = function (root) {
  const s = NovaStore.stats();
  const phaseAvg = Math.round(
    NOVA_DATA.phases.reduce((sum, p) => sum + p.pct, 0) / NOVA_DATA.phases.length
  );

  const phasesHtml = NOVA_DATA.phases.map(p => {
    const cls = p.pct === 100 ? "done" : p.pct > 0 ? "wip" : "";
    return `
      <div class="prog-row">
        <span class="prog-code">${p.code}</span>
        <span class="prog-name">${p.name}</span>
        <div class="bar"><div class="bar-fill ${cls}" style="width:${p.pct}%"></div></div>
        <span class="prog-pct">${p.pct}%</span>
      </div>`;
  }).join("");

  const membersHtml = NOVA_DATA.members.map(m => {
    const ms = NovaStore.memberStats(m.id);
    const cls = ms.pct === 100 ? "done" : ms.pct > 0 ? "wip" : "";
    return `
      <div class="prog-row">
        <span class="prog-code">${m.id}</span>
        <span class="prog-name">${m.name.split("·")[1].trim()}</span>
        <div class="bar"><div class="bar-fill ${cls}" style="width:${ms.pct}%"></div></div>
        <span class="prog-pct">${ms.done}/${ms.total}</span>
      </div>`;
  }).join("");

  root.innerHTML = `
    <div class="stats">
      <div class="stat"><div class="stat-val">${phaseAvg}%</div><div class="stat-lbl">Lộ trình</div></div>
      <div class="stat"><div class="stat-val">${s.done}/${s.total}</div><div class="stat-lbl">Todo xong</div></div>
      <div class="stat"><div class="stat-val">${s.left}</div><div class="stat-lbl">Còn lại</div></div>
      <div class="stat"><div class="stat-val">${NOVA_DATA.graph.nodes}</div><div class="stat-lbl">Graph nodes</div></div>
    </div>

    <div class="panel">
      <div class="panel-head"><span class="panel-title">Giai đoạn</span></div>
      <div class="prog-list">${phasesHtml}</div>
    </div>

    <div class="panel">
      <div class="panel-head"><span class="panel-title">Theo thành viên</span></div>
      <div class="prog-list">${membersHtml}</div>
    </div>
  `;
};
