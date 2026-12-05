window.NovaViews = window.NovaViews || {};

window.NovaViews.graph = function (root, actions) {
  const g = NOVA_DATA.graph;
  actions.innerHTML = `<a class="btn" href="${g.htmlPath}" target="_blank" rel="noopener">Mở toàn màn hình</a>`;

  root.innerHTML = `
    <div class="graph-bar">
      <span><strong>${g.nodes}</strong> nodes</span>
      <span><strong>${g.edges}</strong> edges</span>
      <span><strong>${g.communities}</strong> communities</span>
    </div>
    <iframe class="graph-frame" src="${g.htmlPath}" title="Graphify Knowledge Graph"></iframe>
  `;
};
