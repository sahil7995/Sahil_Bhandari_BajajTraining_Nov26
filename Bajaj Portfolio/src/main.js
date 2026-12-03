import {
  ECOSYSTEM_KPIS,
  GOVERNANCE_PILLARS,
  SUBSIDIARY_ENTITIES,
  TELEMETRY_SERIES,
} from './data.js';

const ALLOCATION_COLORS = [
  '#00A8E8',
  '#00F0FF',
  '#00F5A0',
  '#FF6B00',
  '#83CFFF',
  '#FFB693',
];

let sparklineUidCounter = 0;

/** @type {{
 *   activeSeriesId: string;
 *   sector: string;
 *   searchQuery: string;
 *   sortBy: string;
 *   ledgerSortKey: string;
 *   ledgerSortAsc: boolean;
 *   selectedAllocationIds: string[];
 *   corpusLakhs: number;
 *   weights: Record<string, number>;
 *   selectedEntityId: string | null;
 *   calcMode: 'emi' | 'sip';
 *   loanAmount: number;
 *   interestRate: number;
 *   loanTenureYears: number;
 *   monthlySip: number;
 *   expectedReturn: number;
 *   sipYears: number;
 *   showSchedule: boolean;
 * }} */
const state = {
  activeSeriesId: 'aum',
  sector: 'All',
  searchQuery: '',
  sortBy: 'scale',
  ledgerSortKey: 'scaleValueCr',
  ledgerSortAsc: false,
  selectedAllocationIds: SUBSIDIARY_ENTITIES.map((e) => e.id),
  corpusLakhs: 50,
  weights: SUBSIDIARY_ENTITIES.reduce((acc, e) => {
    acc[e.id] = e.defaultWeightPct;
    return acc;
  }, /** @type {Record<string, number>} */ ({})),
  selectedEntityId: null,
  calcMode: 'emi',
  loanAmount: 2500000,
  interestRate: 8.65,
  loanTenureYears: 15,
  monthlySip: 25000,
  expectedReturn: 14.5,
  sipYears: 12,
  showSchedule: false,
};

/** @param {string} str */
function escapeHtml(str) {
  return String(str)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&#39;');
}

/** @param {number} num */
function formatINR(num) {
  return Math.round(num).toLocaleString('en-IN');
}

/** @param {string} id */
function scrollToSection(id) {
  const el = document.getElementById(id);
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }
}

/**
 * Renders an interactive or static SVG area sparkline inside containerEl
 * @param {HTMLElement} containerEl
 * @param {{ label: string; value: number; formatted: string }[]} points
 * @param {{ height?: number; strokeColor?: string; showAxisLabels?: boolean; interactive?: boolean }} options
 */
function renderSparkline(containerEl, points, options = {}) {
  if (!containerEl || !points.length) return;
  const height = options.height ?? 148;
  const strokeColor = options.strokeColor ?? '#00F0FF';
  const showAxisLabels = options.showAxisLabels ?? true;
  const interactive = options.interactive ?? true;

  const gradId = `spark-grad-${++sparklineUidCounter}`;
  const width = 440;
  const padX = 16;
  const padTop = 18;
  const padBottom = showAxisLabels ? 28 : 12;
  const innerWidth = width - padX * 2;
  const innerHeight = height - padTop - padBottom;

  const values = points.map((p) => p.value);
  const minVal = Math.min(...values);
  const maxVal = Math.max(...values);
  const range = maxVal - minVal || 1;

  const coords = points.map((pt, idx) => {
    const x = padX + (idx / Math.max(points.length - 1, 1)) * innerWidth;
    const normalizedY = (pt.value - minVal) / range;
    const y = padTop + innerHeight - normalizedY * innerHeight;
    return { x, y, ...pt };
  });

  const linePath = coords
    .map((c, idx) => `${idx === 0 ? 'M' : 'L'} ${c.x.toFixed(1)} ${c.y.toFixed(1)}`)
    .join(' ');
  const areaPath = `${linePath} L ${coords[coords.length - 1].x.toFixed(1)} ${(
    padTop + innerHeight
  ).toFixed(1)} L ${coords[0].x.toFixed(1)} ${(padTop + innerHeight).toFixed(1)} Z`;

  let hoveredIdx = null;

  const draw = () => {
    const activeIdx = hoveredIdx !== null ? hoveredIdx : coords.length - 1;
    const activePt = coords[activeIdx];

    const gridLines = [0, 0.5, 1]
      .map((step) => {
        const y = (padTop + step * innerHeight).toFixed(1);
        return `<line x1="${padX}" x2="${width - padX}" y1="${y}" y2="${y}" stroke="rgba(148,163,184,0.1)" stroke-dasharray="3 4" />`;
      })
      .join('');

    const nodesHtml = coords
      .map((pt, idx) => {
        const isActive = idx === activeIdx;
        const axisText = showAxisLabels
          ? `<text x="${pt.x.toFixed(1)}" y="${height - 6}" text-anchor="middle" class="spark-axis-label">${escapeHtml(pt.label)}</text>`
          : '';
        const hitRect = interactive
          ? `<rect data-spark-idx="${idx}" x="${(pt.x - innerWidth / (coords.length * 2)).toFixed(1)}" y="0" width="${(innerWidth / coords.length).toFixed(1)}" height="${height}" fill="transparent" style="cursor:pointer" />`
          : '';
        return `
          <g>
            ${axisText}
            <circle cx="${pt.x.toFixed(1)}" cy="${pt.y.toFixed(1)}" r="${isActive ? 5 : 3}" fill="${isActive ? strokeColor : '#0C122C'}" stroke="${strokeColor}" stroke-width="2" />
            ${hitRect}
          </g>
        `;
      })
      .join('');

    const readoutHtml = interactive
      ? `<div class="sparkline-readout">
           <span class="muted-label">${escapeHtml(activePt.label)}</span>
           <span class="mono-unit tabular-nums" style="color:#fff;font-weight:600">${escapeHtml(activePt.formatted)}</span>
         </div>`
      : '';

    const crosshairHtml = interactive
      ? `<line x1="${activePt.x.toFixed(1)}" x2="${activePt.x.toFixed(1)}" y1="${padTop}" y2="${(padTop + innerHeight).toFixed(1)}" stroke="rgba(0,240,255,0.25)" stroke-width="1" />`
      : '';

    containerEl.innerHTML = `
      <div class="sparkline-wrap">
        ${readoutHtml}
        <svg viewBox="0 0 ${width} ${height}" class="sparkline-svg" role="img" aria-label="Financial performance trajectory chart">
          <defs>
            <linearGradient id="${gradId}" x1="0" y1="0" x2="0" y2="1">
              <stop offset="0%" stop-color="${strokeColor}" stop-opacity="0.28" />
              <stop offset="100%" stop-color="${strokeColor}" stop-opacity="0" />
            </linearGradient>
          </defs>
          ${gridLines}
          <path d="${areaPath}" fill="url(#${gradId})" />
          <path d="${linePath}" fill="none" stroke="${strokeColor}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" />
          ${crosshairHtml}
          ${nodesHtml}
        </svg>
      </div>
    `;

    if (interactive) {
      containerEl.querySelectorAll('[data-spark-idx]').forEach((rect) => {
        rect.addEventListener('mouseenter', () => {
          hoveredIdx = Number(rect.getAttribute('data-spark-idx'));
          draw();
        });
        rect.addEventListener('click', () => {
          hoveredIdx = Number(rect.getAttribute('data-spark-idx'));
          draw();
        });
      });
      const svg = containerEl.querySelector('svg');
      if (svg) {
        svg.addEventListener('mouseleave', () => {
          if (hoveredIdx !== null) {
            hoveredIdx = null;
            draw();
          }
        });
      }
    }
  };

  draw();
}

/* ---------- Hero Telemetry & KPI Strip ---------- */
function renderHeroTelemetry() {
  const series =
    TELEMETRY_SERIES.find((s) => s.id === state.activeSeriesId) || TELEMETRY_SERIES[0];

  const labelEl = document.getElementById('telemetry-label');
  const valEl = document.getElementById('telemetry-value');
  const deltaEl = document.getElementById('telemetry-delta');
  const unitEl = document.getElementById('telemetry-unit');
  const chartEl = document.getElementById('hero-sparkline-container');

  if (labelEl) labelEl.textContent = series.label;
  if (valEl) valEl.textContent = series.headlineValue;
  if (deltaEl) deltaEl.textContent = series.deltaText;
  if (unitEl) unitEl.textContent = series.unit;
  if (chartEl) {
    renderSparkline(chartEl, series.points, { height: 156 });
  }

  document.querySelectorAll('#telemetry-tabs [data-series]').forEach((btn) => {
    const isActive = btn.getAttribute('data-series') === state.activeSeriesId;
    btn.classList.toggle('is-active', isActive);
    btn.setAttribute('aria-selected', String(isActive));
  });
}

function renderKpiStrip() {
  const strip = document.getElementById('kpi-strip');
  if (!strip) return;
  strip.innerHTML = ECOSYSTEM_KPIS.map(
    (kpi) => `
      <div class="glass-panel kpi-tile">
        <p class="muted-label">${escapeHtml(kpi.label)}</p>
        <p class="kpi-value tabular-nums">${escapeHtml(kpi.value)}</p>
        <p class="kpi-context">${escapeHtml(kpi.context)}</p>
      </div>
    `
  ).join('');
}

/* ---------- Subsidiary Portfolio Grid ---------- */
function renderEntityGrid() {
  const grid = document.getElementById('entity-grid');
  if (!grid) return;

  const q = state.searchQuery.trim().toLowerCase();
  const filtered = SUBSIDIARY_ENTITIES.filter((entity) => {
    const matchesSector = state.sector === 'All' || entity.sector === state.sector;
    const matchesQuery =
      !q ||
      entity.name.toLowerCase().includes(q) ||
      entity.ticker.toLowerCase().includes(q) ||
      entity.summary.toLowerCase().includes(q) ||
      entity.products.some((p) => p.toLowerCase().includes(q));
    return matchesSector && matchesQuery;
  }).sort((a, b) => {
    if (state.sortBy === 'growth') return b.yoyGrowthPct - a.yoyGrowthPct;
    if (state.sortBy === 'pat') return b.patCr - a.patCr;
    return b.scaleValueCr - a.scaleValueCr;
  });

  if (filtered.length === 0) {
    grid.innerHTML = `
      <div class="glass-panel empty-state-box">
        <p class="empty-state-title">No ecosystem entities match “${escapeHtml(state.searchQuery)}”</p>
        <p class="empty-state-desc">Reset filters or clear your search query to inspect all operating subsidiaries.</p>
        <button type="button" id="reset-filters-btn" class="btn btn-glass btn-sm" style="margin-top:1.25rem">
          Reset Filters
        </button>
      </div>
    `;
    const resetBtn = document.getElementById('reset-filters-btn');
    if (resetBtn) {
      resetBtn.addEventListener('click', () => {
        state.sector = 'All';
        state.searchQuery = '';
        const searchEl = /** @type {HTMLInputElement | null} */ (document.getElementById('entity-search'));
        if (searchEl) searchEl.value = '';
        syncSectorTabs();
        renderEntityGrid();
      });
    }
    return;
  }

  grid.innerHTML = filtered
    .map((entity) => {
      const inSim = state.selectedAllocationIds.includes(entity.id);
      return `
        <article class="glass-panel entity-card">
          <div>
            <div class="entity-meta-row">
              <span class="entity-meta-left">${escapeHtml(entity.sector)} · Est. ${escapeHtml(entity.established)}</span>
              <span class="entity-ticker">${escapeHtml(entity.ticker)}</span>
            </div>
            <h3 class="entity-name">${escapeHtml(entity.name)}</h3>
            <p class="entity-summary">${escapeHtml(entity.summary)}</p>

            <div class="entity-scale-row">
              <div>
                <p class="muted-label">${escapeHtml(entity.scaleLabel)}</p>
                <p class="entity-scale-value tabular-nums">₹${formatINR(entity.scaleValueCr)} Cr</p>
              </div>
              <div class="delta-chip tabular-nums">
                <svg viewBox="0 0 24 24" width="12" height="12" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                  <polyline points="23 6 13.5 15.5 8.5 10.5 1 18" />
                  <polyline points="17 6 23 6 23 12" />
                </svg>
                <span>+${entity.yoyGrowthPct.toFixed(1)}% YoY</span>
              </div>
            </div>

            <div class="entity-spark-wrap" data-mini-spark="${entity.id}"></div>

            <div class="entity-ratios">
              <div>
                <span class="muted-label">PAT (FY25)</span>
                <span class="ratio-val tabular-nums">₹${formatINR(entity.patCr)} Cr</span>
              </div>
              <div>
                <span class="muted-label">${escapeHtml(entity.efficiencyMetricLabel)}</span>
                <span class="ratio-val tabular-nums">${escapeHtml(entity.efficiencyMetricValue)}</span>
              </div>
            </div>
          </div>

          <div class="entity-card-footer">
            <button type="button" data-toggle-sim="${entity.id}" class="btn btn-glass btn-sm ${inSim ? 'btn-sim-active' : ''}">
              ${inSim ? 'Included in Simulator' : 'Add to Simulator'}
            </button>
            <button type="button" data-inspect-entity="${entity.id}" class="inspect-link-btn">
              <span>Inspect Entity</span>
              <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                <line x1="7" y1="17" x2="17" y2="7" />
                <polyline points="7 7 17 7 17 17" />
              </svg>
            </button>
          </div>
        </article>
      `;
    })
    .join('');

  // Render mini sparklines
  filtered.forEach((entity) => {
    const slot = grid.querySelector(`[data-mini-spark="${entity.id}"]`);
    if (slot) {
      const pts = entity.quarterlyTrend.map((q) => ({
        label: q.quarter,
        value: q.value,
        formatted: `₹${formatINR(q.value)} Cr`,
      }));
      renderSparkline(/** @type {HTMLElement} */ (slot), pts, {
        height: 76,
        showAxisLabels: false,
        interactive: false,
      });
    }
  });

  // Bind footer buttons
  grid.querySelectorAll('[data-toggle-sim]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const id = btn.getAttribute('data-toggle-sim');
      if (id) toggleAllocationEntity(id);
    });
  });

  grid.querySelectorAll('[data-inspect-entity]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const id = btn.getAttribute('data-inspect-entity');
      if (id) openEntityDrawer(id);
    });
  });
}

function syncSectorTabs() {
  document.querySelectorAll('#sector-tabs [data-sector]').forEach((btn) => {
    const active = btn.getAttribute('data-sector') === state.sector;
    btn.classList.toggle('is-active', active);
    btn.setAttribute('aria-selected', String(active));
  });
}

/* ---------- Performance Ledger & Allocation Modeler ---------- */
function renderLedgerTable() {
  const tbody = document.getElementById('ledger-tbody');
  if (!tbody) return;

  const sorted = [...SUBSIDIARY_ENTITIES].sort((a, b) => {
    const key = state.ledgerSortKey;
    const valA = a[key];
    const valB = b[key];
    if (typeof valA === 'string' && typeof valB === 'string') {
      return state.ledgerSortAsc ? valA.localeCompare(valB) : valB.localeCompare(valA);
    }
    return state.ledgerSortAsc
      ? Number(valA) - Number(valB)
      : Number(valB) - Number(valA);
  });

  tbody.innerHTML = sorted
    .map(
      (entity) => `
      <tr class="clickable-row" data-row-entity="${entity.id}">
        <td>
          <p class="td-entity-name">${escapeHtml(entity.name)}</p>
          <p class="td-entity-sub">${escapeHtml(entity.sector)} · ${escapeHtml(entity.ticker)}</p>
        </td>
        <td class="text-right td-mono tabular-nums" style="color:#fff">₹${formatINR(entity.scaleValueCr)}</td>
        <td class="text-right td-mono tabular-nums" style="color:#cbd5e1">₹${formatINR(entity.patCr)}</td>
        <td class="text-right td-mono td-growth tabular-nums">↗ +${entity.yoyGrowthPct.toFixed(1)}%</td>
        <td class="text-right td-mono tabular-nums" style="font-size:0.75rem;color:#cbd5e1">${escapeHtml(entity.efficiencyMetricValue)}</td>
        <td class="text-right">
          <button type="button" class="btn-icon" style="width:30px;height:30px" data-row-inspect="${entity.id}" aria-label="Inspect ${escapeHtml(entity.name)}">
            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <line x1="7" y1="17" x2="17" y2="7" />
              <polyline points="7 7 17 7 17 17" />
            </svg>
          </button>
        </td>
      </tr>
    `
    )
    .join('');

  tbody.querySelectorAll('[data-row-entity]').forEach((row) => {
    row.addEventListener('click', () => {
      const id = row.getAttribute('data-row-entity');
      if (id) openEntityDrawer(id);
    });
  });
}

function renderAllocator() {
  const body = document.getElementById('allocator-body');
  if (!body) return;

  const activeEntities = SUBSIDIARY_ENTITIES.filter((e) =>
    state.selectedAllocationIds.includes(e.id)
  );

  if (activeEntities.length === 0) {
    body.innerHTML = `
      <div style="padding:3rem 0;text-align:center">
        <p style="font-size:0.875rem;font-weight:500;color:#fff">No entities selected for simulation.</p>
        <p class="muted-label" style="margin-top:0.35rem">Add entities from the Holdings grid above or restore default weights.</p>
        <button type="button" id="restore-basket-btn" class="btn btn-primary btn-sm" style="margin-top:1rem">
          Restore Ecosystem Basket
        </button>
      </div>
    `;
    const restoreBtn = document.getElementById('restore-basket-btn');
    if (restoreBtn) {
      restoreBtn.addEventListener('click', resetAllocationDefaults);
    }
    return;
  }

  const totalRaw = activeEntities.reduce((sum, e) => sum + (state.weights[e.id] ?? 0), 0);
  let blendedCagr = 0;
  let blendedYield = 0;

  const slices = activeEntities.map((entity, idx) => {
    const pct = totalRaw === 0 ? 0 : ((state.weights[entity.id] ?? 0) / totalRaw) * 100;
    blendedCagr += (pct / 100) * entity.expectedCagrPct;
    blendedYield += (pct / 100) * entity.dividendYieldPct;
    return {
      entity,
      pct,
      color: ALLOCATION_COLORS[idx % ALLOCATION_COLORS.length],
    };
  });

  const projected5YrLakhs = state.corpusLakhs * Math.pow(1 + blendedCagr / 100, 5);

  const radius = 56;
  const circumference = 2 * Math.PI * radius;
  let cumulativeOffset = 0;

  const donutArcs = slices
    .map((slice) => {
      const dashLength = (slice.pct / 100) * circumference;
      const dashOffset = -cumulativeOffset;
      cumulativeOffset += dashLength;
      return `<circle cx="72" cy="72" r="${radius}" fill="none" stroke="${slice.color}" stroke-width="14" stroke-dasharray="${dashLength.toFixed(2)} ${circumference.toFixed(2)}" stroke-dashoffset="${dashOffset.toFixed(2)}" transform="rotate(-90 72 72)" />`;
    })
    .join('');

  const weightSlidersHtml = slices
    .map(
      ({ entity, pct, color }) => `
      <div class="weight-item">
        <div class="slider-label-row">
          <span class="weight-name-wrap">
            <span class="weight-swatch" style="background:${color}" aria-hidden="true"></span>
            <span class="weight-name">${escapeHtml(entity.name)}</span>
          </span>
          <span class="mono-unit tabular-nums" style="flex-shrink:0">${pct.toFixed(1)}% · ${entity.expectedCagrPct}% est.</span>
        </div>
        <input
          type="range"
          min="0"
          max="100"
          step="1"
          value="${state.weights[entity.id] ?? 0}"
          data-weight-slider="${entity.id}"
          aria-label="Weight for ${escapeHtml(entity.name)}"
          class="luminescent-slider"
        />
      </div>
    `
    )
    .join('');

  body.innerHTML = `
    <div class="allocator-top">
      <div class="donut-wrap">
        <svg width="144" height="144" viewBox="0 0 144 144" aria-label="Allocation breakdown chart">
          <circle cx="72" cy="72" r="${radius}" fill="none" stroke="rgba(148,163,184,0.12)" stroke-width="14" />
          ${donutArcs}
        </svg>
        <div class="donut-center">
          <span class="muted-label" style="font-size:11px">Blended CAGR</span>
          <span class="donut-center-val tabular-nums" id="alloc-cagr-val">${blendedCagr.toFixed(1)}%</span>
        </div>
      </div>

      <div class="allocator-stats">
        <div>
          <div class="slider-label-row">
            <label for="corpus-slider" class="muted-label">Simulated Capital (₹ Lakhs)</label>
            <span id="corpus-readout" class="mono-unit tabular-nums" style="color:#fff;font-weight:600">₹${state.corpusLakhs} L</span>
          </div>
          <input id="corpus-slider" type="range" min="5" max="500" step="5" value="${state.corpusLakhs}" class="luminescent-slider" style="margin-top:0.5rem" />
        </div>

        <div class="allocator-kpis">
          <div>
            <span class="muted-label" style="display:block">5-Year Projected Value</span>
            <span id="alloc-proj-val" class="allocator-kpi-val tabular-nums" style="display:block">₹${projected5YrLakhs.toFixed(1)} L</span>
          </div>
          <div>
            <span class="muted-label" style="display:block">Blended Yield</span>
            <span id="alloc-yield-val" class="allocator-kpi-mono tabular-nums" style="display:block">${blendedYield.toFixed(2)}% p.a.</span>
          </div>
        </div>
      </div>
    </div>

    <div class="weights-section">
      <div class="weights-header">
        <span style="font-weight:600;color:#cbd5e1">Subsidiary Weighting (${activeEntities.length} active)</span>
        <button type="button" id="normalize-weights-btn" class="link-action">
          Normalize to 100% (${totalRaw}%)
        </button>
      </div>
      ${weightSlidersHtml}
    </div>
  `;

  const corpusSlider = /** @type {HTMLInputElement | null} */ (document.getElementById('corpus-slider'));
  if (corpusSlider) {
    corpusSlider.addEventListener('input', () => {
      state.corpusLakhs = Number(corpusSlider.value);
      renderAllocator();
    });
  }

  body.querySelectorAll('[data-weight-slider]').forEach((slider) => {
    slider.addEventListener('input', () => {
      const id = slider.getAttribute('data-weight-slider');
      if (id) {
        state.weights[id] = Number(/** @type {HTMLInputElement} */ (slider).value);
        renderAllocator();
      }
    });
  });

  const normalizeBtn = document.getElementById('normalize-weights-btn');
  if (normalizeBtn) {
    normalizeBtn.addEventListener('click', () => {
      if (totalRaw === 0) {
        const eq = Math.round(100 / activeEntities.length);
        activeEntities.forEach((e, idx) => {
          state.weights[e.id] =
            idx === activeEntities.length - 1
              ? 100 - eq * (activeEntities.length - 1)
              : eq;
        });
      } else {
        let running = 0;
        activeEntities.forEach((e, idx) => {
          if (idx === activeEntities.length - 1) {
            state.weights[e.id] = Math.max(0, 100 - running);
          } else {
            const rounded = Math.round(((state.weights[e.id] ?? 0) / totalRaw) * 100);
            state.weights[e.id] = rounded;
            running += rounded;
          }
        });
      }
      renderAllocator();
    });
  }
}

function toggleAllocationEntity(id) {
  if (state.selectedAllocationIds.includes(id)) {
    state.selectedAllocationIds = state.selectedAllocationIds.filter((item) => item !== id);
  } else {
    state.selectedAllocationIds = [...state.selectedAllocationIds, id];
  }
  renderEntityGrid();
  renderAllocator();
  if (state.selectedEntityId === id) {
    openEntityDrawer(id);
  }
}

function resetAllocationDefaults() {
  SUBSIDIARY_ENTITIES.forEach((e) => {
    state.weights[e.id] = e.defaultWeightPct;
  });
  state.corpusLakhs = 50;
  state.selectedAllocationIds = SUBSIDIARY_ENTITIES.map((e) => e.id);
  renderEntityGrid();
  renderAllocator();
}

/* ---------- Entity Deep-Dive Drawer ---------- */
function openEntityDrawer(entityId) {
  const entity = SUBSIDIARY_ENTITIES.find((e) => e.id === entityId);
  const backdrop = document.getElementById('entity-drawer-backdrop');
  const content = document.getElementById('drawer-content');
  if (!entity || !backdrop || !content) return;

  state.selectedEntityId = entityId;
  const inSim = state.selectedAllocationIds.includes(entity.id);

  const productsHtml = entity.products
    .map(
      (prod, idx) =>
        `<span><span class="mono-unit" style="color:#00f0ff;font-size:0.75rem">0${idx + 1}.</span> ${escapeHtml(prod)}</span>`
    )
    .join('');

  const highlightsHtml = entity.highlights
    .map(
      (hl) => `
      <li>
        <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="#00F5A0" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink:0;margin-top:2px" aria-hidden="true">
          <polyline points="20 6 9 17 4 12" />
        </svg>
        <span>${escapeHtml(hl)}</span>
      </li>
    `
    )
    .join('');

  content.innerHTML = `
    <div class="drawer-header">
      <div>
        <p style="font-size:0.75rem;font-weight:500;color:#83cfff">
          ${escapeHtml(entity.sector)} · ${escapeHtml(entity.ticker)} · Est. ${escapeHtml(entity.established)}
        </p>
        <h2 id="drawer-entity-title" class="drawer-title">${escapeHtml(entity.name)}</h2>
      </div>
      <button type="button" id="drawer-close-x" class="btn-icon" aria-label="Close entity details">
        <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
          <line x1="18" y1="6" x2="6" y2="18" />
          <line x1="6" y1="6" x2="18" y2="18" />
        </svg>
      </button>
    </div>

    <p style="margin-top:1.25rem;font-size:0.875rem;line-height:1.65;color:#cbd5e1">
      ${escapeHtml(entity.summary)}
    </p>

    <div class="drawer-stats-grid">
      <div>
        <p class="muted-label">${escapeHtml(entity.scaleLabel)}</p>
        <p class="kpi-value tabular-nums" style="font-size:1.25rem">₹${formatINR(entity.scaleValueCr)} Cr</p>
      </div>
      <div>
        <p class="muted-label">YoY Growth Rate</p>
        <p class="kpi-value tabular-nums" style="font-size:1.25rem;color:#00f5a0">↗ +${entity.yoyGrowthPct.toFixed(1)}%</p>
      </div>
      <div>
        <p class="muted-label">Net Profit (FY25 PAT)</p>
        <p class="ratio-val tabular-nums" style="font-size:1rem">₹${formatINR(entity.patCr)} Cr</p>
      </div>
      <div>
        <p class="muted-label">${escapeHtml(entity.efficiencyMetricLabel)}</p>
        <p class="ratio-val tabular-nums" style="font-size:1rem">${escapeHtml(entity.efficiencyMetricValue)}</p>
      </div>
    </div>

    <div class="drawer-chart-box">
      <p class="muted-label" style="margin-bottom:0.75rem;font-weight:600">6-Quarter Scale Trajectory (₹ Crore)</p>
      <div id="drawer-sparkline"></div>
    </div>

    <div class="drawer-list-block">
      <h3 class="muted-label" style="font-weight:600">Core Financial Product Lines</h3>
      <div class="drawer-products">${productsHtml}</div>
    </div>

    <div class="drawer-list-block" style="padding-top:1.25rem;border-top:1px solid rgba(148,163,184,0.12)">
      <h3 class="muted-label" style="font-weight:600">Institutional Moat &amp; Execution Highlights</h3>
      <ul class="drawer-highlights">${highlightsHtml}</ul>
    </div>

    <div class="drawer-footer">
      <button type="button" id="drawer-toggle-sim" class="btn ${inSim ? 'btn-glass btn-sim-active' : 'btn-primary'}">
        ${inSim ? 'In Portfolio Simulator' : '+ Add to Allocation Simulator'}
      </button>
      <button type="button" id="drawer-close-btn" class="btn btn-glass">Close</button>
    </div>
  `;

  backdrop.hidden = false;

  const drawerSparkEl = document.getElementById('drawer-sparkline');
  if (drawerSparkEl) {
    renderSparkline(
      drawerSparkEl,
      entity.quarterlyTrend.map((q) => ({
        label: q.quarter,
        value: q.value,
        formatted: `₹${formatINR(q.value)} Cr`,
      })),
      { height: 148 }
    );
  }

  document.getElementById('drawer-close-x')?.addEventListener('click', closeEntityDrawer);
  document.getElementById('drawer-close-btn')?.addEventListener('click', closeEntityDrawer);
  document.getElementById('drawer-toggle-sim')?.addEventListener('click', () => {
    toggleAllocationEntity(entity.id);
  });
}

function closeEntityDrawer() {
  const backdrop = document.getElementById('entity-drawer-backdrop');
  if (backdrop) backdrop.hidden = true;
  state.selectedEntityId = null;
}

/* ---------- Consumer EMI & Wealth SIP Calculator ---------- */
function computeEmi() {
  const monthlyRate = state.interestRate / 12 / 100;
  const months = state.loanTenureYears * 12;
  const factor = Math.pow(1 + monthlyRate, months);
  const emi =
    monthlyRate === 0
      ? state.loanAmount / months
      : (state.loanAmount * monthlyRate * factor) / (factor - 1);
  const totalPayment = emi * months;
  const totalInterest = totalPayment - state.loanAmount;
  const principalShare = (state.loanAmount / totalPayment) * 100;

  const schedule = [];
  let balance = state.loanAmount;
  for (let yr = 1; yr <= state.loanTenureYears; yr++) {
    let yrPrincipal = 0;
    let yrInterest = 0;
    for (let m = 1; m <= 12; m++) {
      const interestForMonth = balance * monthlyRate;
      const principalForMonth = Math.min(balance, emi - interestForMonth);
      yrInterest += interestForMonth;
      yrPrincipal += principalForMonth;
      balance = Math.max(0, balance - principalForMonth);
    }
    schedule.push({
      year: yr,
      col1: Math.round(yrPrincipal),
      col2: Math.round(yrInterest),
      col3: Math.round(balance),
    });
  }

  return {
    primary: Math.round(emi),
    secondary: Math.round(totalInterest),
    tertiary: Math.round(totalPayment),
    leftShare: principalShare,
    schedule,
  };
}

function computeSip() {
  const monthlyRate = state.expectedReturn / 12 / 100;
  const months = state.sipYears * 12;
  const futureValue =
    monthlyRate === 0
      ? state.monthlySip * months
      : state.monthlySip *
        ((Math.pow(1 + monthlyRate, months) - 1) / monthlyRate) *
        (1 + monthlyRate);
  const totalInvested = state.monthlySip * months;
  const wealthGain = futureValue - totalInvested;
  const investedShare = (totalInvested / futureValue) * 100;

  const schedule = [];
  for (let yr = 1; yr <= state.sipYears; yr++) {
    const m = yr * 12;
    const investedYr = state.monthlySip * m;
    const corpusYr =
      monthlyRate === 0
        ? investedYr
        : state.monthlySip *
          ((Math.pow(1 + monthlyRate, m) - 1) / monthlyRate) *
          (1 + monthlyRate);
    schedule.push({
      year: yr,
      col1: Math.round(investedYr),
      col2: Math.round(corpusYr - investedYr),
      col3: Math.round(corpusYr),
    });
  }

  return {
    primary: Math.round(futureValue),
    secondary: Math.round(totalInvested),
    tertiary: Math.round(wealthGain),
    leftShare: investedShare,
    schedule,
  };
}

function renderCalculatorInputs() {
  const container = document.getElementById('calc-inputs-container');
  if (!container) return;

  if (state.calcMode === 'emi') {
    container.innerHTML = `
      <div>
        <div class="calc-input-header">
          <label for="loan-amount-input">Loan Principal (₹)</label>
          <input id="loan-amount-input" type="number" min="100000" max="50000000" step="50000" value="${state.loanAmount}" class="num-input-box tabular-nums" />
        </div>
        <input id="loan-amount-slider" type="range" min="100000" max="25000000" step="100000" value="${Math.min(25000000, state.loanAmount)}" aria-label="Loan Principal Slider" class="luminescent-slider" style="margin-top:0.75rem" />
        <div class="slider-bounds"><span>₹1L</span><span>₹2.5Cr</span></div>
      </div>

      <div>
        <div class="calc-input-header">
          <label for="interest-rate-input">Annual Interest Rate (% p.a.)</label>
          <input id="interest-rate-input" type="number" min="6" max="24" step="0.05" value="${state.interestRate}" class="num-input-box tabular-nums" style="width:6.5rem" />
        </div>
        <input id="interest-rate-slider" type="range" min="6.5" max="20" step="0.05" value="${Math.min(20, state.interestRate)}" aria-label="Interest Rate Slider" class="luminescent-slider" style="margin-top:0.75rem" />
        <div class="slider-bounds"><span>6.5%</span><span>20.0%</span></div>
      </div>

      <div>
        <div class="calc-input-header">
          <label for="tenure-input">Repayment Tenure (Years)</label>
          <input id="tenure-input" type="number" min="1" max="30" step="1" value="${state.loanTenureYears}" class="num-input-box tabular-nums" style="width:5.5rem" />
        </div>
        <input id="tenure-slider" type="range" min="1" max="30" step="1" value="${state.loanTenureYears}" aria-label="Loan Tenure Slider" class="luminescent-slider" style="margin-top:0.75rem" />
        <div class="slider-bounds"><span>1 Yr</span><span>30 Yrs</span></div>
      </div>
    `;

    const bindPair = (inputId, sliderId, key, min, max) => {
      const inp = /** @type {HTMLInputElement | null} */ (document.getElementById(inputId));
      const sld = /** @type {HTMLInputElement | null} */ (document.getElementById(sliderId));
      inp?.addEventListener('input', () => {
        const val = Math.max(min, Math.min(max, Number(inp.value) || min));
        state[key] = val;
        if (sld) sld.value = String(Math.min(Number(sld.max), val));
        renderCalculatorOutputs();
      });
      sld?.addEventListener('input', () => {
        const val = Number(sld.value);
        state[key] = val;
        if (inp) inp.value = String(val);
        renderCalculatorOutputs();
      });
    };

    bindPair('loan-amount-input', 'loan-amount-slider', 'loanAmount', 100000, 50000000);
    bindPair('interest-rate-input', 'interest-rate-slider', 'interestRate', 6, 24);
    bindPair('tenure-input', 'tenure-slider', 'loanTenureYears', 1, 30);
  } else {
    container.innerHTML = `
      <div>
        <div class="calc-input-header">
          <label for="sip-amount-input">Monthly SIP Contribution (₹)</label>
          <input id="sip-amount-input" type="number" min="500" max="1000000" step="500" value="${state.monthlySip}" class="num-input-box tabular-nums" />
        </div>
        <input id="sip-amount-slider" type="range" min="1000" max="250000" step="1000" value="${Math.min(250000, state.monthlySip)}" aria-label="Monthly SIP Slider" class="luminescent-slider" style="margin-top:0.75rem" />
        <div class="slider-bounds"><span>₹1,000</span><span>₹2,50,000</span></div>
      </div>

      <div>
        <div class="calc-input-header">
          <label for="sip-return-input">Expected Annual Return (% CAGR)</label>
          <input id="sip-return-input" type="number" min="4" max="28" step="0.5" value="${state.expectedReturn}" class="num-input-box tabular-nums" style="width:6.5rem" />
        </div>
        <input id="sip-return-slider" type="range" min="6" max="24" step="0.5" value="${Math.min(24, state.expectedReturn)}" aria-label="Expected CAGR Slider" class="luminescent-slider" style="margin-top:0.75rem" />
        <div class="slider-bounds"><span>6.0%</span><span>24.0%</span></div>
      </div>

      <div>
        <div class="calc-input-header">
          <label for="sip-years-input">Investment Horizon (Years)</label>
          <input id="sip-years-input" type="number" min="1" max="35" step="1" value="${state.sipYears}" class="num-input-box tabular-nums" style="width:5.5rem" />
        </div>
        <input id="sip-years-slider" type="range" min="1" max="35" step="1" value="${state.sipYears}" aria-label="Investment Horizon Slider" class="luminescent-slider" style="margin-top:0.75rem" />
        <div class="slider-bounds"><span>1 Yr</span><span>35 Yrs</span></div>
      </div>
    `;

    const bindPair = (inputId, sliderId, key, min, max) => {
      const inp = /** @type {HTMLInputElement | null} */ (document.getElementById(inputId));
      const sld = /** @type {HTMLInputElement | null} */ (document.getElementById(sliderId));
      inp?.addEventListener('input', () => {
        const val = Math.max(min, Math.min(max, Number(inp.value) || min));
        state[key] = val;
        if (sld) sld.value = String(Math.min(Number(sld.max), val));
        renderCalculatorOutputs();
      });
      sld?.addEventListener('input', () => {
        const val = Number(sld.value);
        state[key] = val;
        if (inp) inp.value = String(val);
        renderCalculatorOutputs();
      });
    };

    bindPair('sip-amount-input', 'sip-amount-slider', 'monthlySip', 500, 1000000);
    bindPair('sip-return-input', 'sip-return-slider', 'expectedReturn', 4, 28);
    bindPair('sip-years-input', 'sip-years-slider', 'sipYears', 1, 35);
  }
}

function renderCalculatorOutputs() {
  const isEmi = state.calcMode === 'emi';
  const data = isEmi ? computeEmi() : computeSip();

  const summaryEl = document.getElementById('calc-summary-metrics');
  if (summaryEl) {
    summaryEl.innerHTML = `
      <div>
        <p class="muted-label">${isEmi ? 'Monthly EMI' : 'Projected Final Corpus'}</p>
        <p class="calc-metric-primary tabular-nums">₹${formatINR(data.primary)}</p>
      </div>
      <div>
        <p class="muted-label">${isEmi ? 'Total Interest Payable' : 'Total Capital Invested'}</p>
        <p class="calc-metric-warm tabular-nums">₹${formatINR(data.secondary)}</p>
      </div>
      <div>
        <p class="muted-label">${isEmi ? 'Total Repayment' : 'Estimated Wealth Gain'}</p>
        <p class="calc-metric-emerald tabular-nums">₹${formatINR(data.tertiary)}</p>
      </div>
    `;
  }

  const propLeftLabel = document.getElementById('prop-label-left');
  const propRightLabel = document.getElementById('prop-label-right');
  const propBarLeft = document.getElementById('prop-bar-left');
  const propBarRight = document.getElementById('prop-bar-right');
  const chartTitle = document.getElementById('calc-chart-title');

  if (propLeftLabel) {
    propLeftLabel.textContent = isEmi
      ? `Principal (${data.leftShare.toFixed(1)}%)`
      : `Invested (${data.leftShare.toFixed(1)}%)`;
  }
  if (propRightLabel) {
    propRightLabel.textContent = isEmi
      ? `Interest (${(100 - data.leftShare).toFixed(1)}%)`
      : `Compounded Gain (${(100 - data.leftShare).toFixed(1)}%)`;
  }
  if (propBarLeft) propBarLeft.style.width = `${data.leftShare}%`;
  if (propBarRight) {
    propBarRight.style.width = `${100 - data.leftShare}%`;
    propBarRight.classList.toggle('is-emerald', !isEmi);
  }
  if (chartTitle) {
    chartTitle.textContent = isEmi
      ? 'Annual Closing Principal Balance Curve (₹)'
      : 'Annual Compounded Corpus Growth Curve (₹)';
  }

  const calcChartEl = document.getElementById('calc-sparkline-container');
  if (calcChartEl) {
    renderSparkline(
      calcChartEl,
      data.schedule.map((row) => ({
        label: `Yr ${row.year}`,
        value: row.col3,
        formatted: `₹${formatINR(row.col3)}`,
      })),
      { height: 150, strokeColor: isEmi ? '#00F0FF' : '#00F5A0' }
    );
  }

  // Schedule panel
  const schedulePanel = document.getElementById('calc-schedule-panel');
  const scheduleTitle = document.getElementById('schedule-title');
  const scheduleThead = document.getElementById('schedule-thead');
  const scheduleTbody = document.getElementById('schedule-tbody');

  if (schedulePanel) {
    schedulePanel.hidden = !state.showSchedule;
  }
  if (state.showSchedule && scheduleTitle && scheduleThead && scheduleTbody) {
    scheduleTitle.textContent = isEmi
      ? 'Annual Loan Amortization Schedule'
      : 'Annual SIP Wealth Accumulation Schedule';
    scheduleThead.innerHTML = `
      <tr>
        <th>Year</th>
        <th class="text-right">${isEmi ? 'Principal Paid' : 'Cumulative Invested'}</th>
        <th class="text-right">${isEmi ? 'Interest Paid' : 'Compounded Gain'}</th>
        <th class="text-right">${isEmi ? 'Closing Balance' : 'Projected Corpus'}</th>
      </tr>
    `;
    scheduleTbody.innerHTML = data.schedule
      .map(
        (row) => `
        <tr>
          <td style="font-weight:600;color:#fff">Year ${row.year}</td>
          <td class="text-right tabular-nums" style="color:#83cfff">₹${formatINR(row.col1)}</td>
          <td class="text-right tabular-nums" style="color:${isEmi ? '#ffb693' : '#00f5a0'}">₹${formatINR(row.col2)}</td>
          <td class="text-right tabular-nums" style="color:#fff">₹${formatINR(row.col3)}</td>
        </tr>
      `
      )
      .join('');
  }
}

function downloadScheduleCsv() {
  const isEmi = state.calcMode === 'emi';
  const data = isEmi ? computeEmi() : computeSip();
  let csv = isEmi
    ? 'Year,Principal Paid (INR),Interest Paid (INR),Closing Balance (INR)\n'
    : 'Year,Total Invested (INR),Estimated Gain (INR),Projected Corpus (INR)\n';
  data.schedule.forEach((row) => {
    csv += `${row.year},${row.col1},${row.col2},${row.col3}\n`;
  });

  const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = isEmi ? 'bajaj-emi-schedule.csv' : 'bajaj-sip-projection.csv';
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(url);
}

/* ---------- Governance & Inquiry Form ---------- */
function renderGovernance() {
  const list = document.getElementById('governance-list');
  if (!list) return;
  list.innerHTML = GOVERNANCE_PILLARS.map(
    (pillar) => `
      <div class="governance-row">
        <div class="gov-index">${escapeHtml(pillar.index)}</div>
        <div class="gov-copy">
          <h3 class="gov-title">${escapeHtml(pillar.title)}</h3>
          <p class="gov-desc">${escapeHtml(pillar.description)}</p>
        </div>
        <div class="gov-metric tabular-nums">${escapeHtml(pillar.metric)}</div>
      </div>
    `
  ).join('');
}

function initInquiryForm() {
  const form = /** @type {HTMLFormElement | null} */ (document.getElementById('inquiry-form'));
  const successBox = document.getElementById('inquiry-success');
  if (!form || !successBox) return;

  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const nameEl = /** @type {HTMLInputElement} */ (document.getElementById('inq-name'));
    const orgEl = /** @type {HTMLInputElement} */ (document.getElementById('inq-org'));
    const emailEl = /** @type {HTMLInputElement} */ (document.getElementById('inq-email'));
    const focusEl = /** @type {HTMLSelectElement} */ (document.getElementById('inq-focus'));
    const notesEl = /** @type {HTMLTextAreaElement} */ (document.getElementById('inq-notes'));

    const errName = document.getElementById('err-name');
    const errEmail = document.getElementById('err-email');
    const errNotes = document.getElementById('err-notes');

    const name = nameEl.value.trim();
    const email = emailEl.value.trim();
    const notes = notesEl.value.trim();
    let hasError = false;

    if (errName) {
      if (!name) {
        errName.textContent = 'Please enter your full name.';
        errName.hidden = false;
        hasError = true;
      } else {
        errName.hidden = true;
      }
    }

    if (errEmail) {
      if (!email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        errEmail.textContent = 'Please provide a valid institutional or work email.';
        errEmail.hidden = false;
        hasError = true;
      } else {
        errEmail.hidden = true;
      }
    }

    if (errNotes) {
      if (!notes || notes.length < 10) {
        errNotes.textContent =
          'Please include a brief summary of your inquiry (at least 10 characters).';
        errNotes.hidden = false;
        hasError = true;
      } else {
        errNotes.hidden = true;
      }
    }

    if (hasError) return;

    form.hidden = true;
    successBox.hidden = false;
    successBox.innerHTML = `
      <div style="display:flex;align-items:flex-start;gap:0.75rem">
        <svg viewBox="0 0 24 24" width="20" height="20" fill="none" stroke="#00F5A0" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink:0;margin-top:2px" aria-hidden="true">
          <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14" />
          <polyline points="22 4 12 14.01 9 11.01" />
        </svg>
        <div>
          <p style="font-family:var(--font-display);font-size:1.125rem;font-weight:600;color:#fff">
            Inquiry Logged for ${escapeHtml(name)}
          </p>
          <p style="margin-top:0.35rem;font-size:0.875rem;color:#cbd5e1">
            Your brief request for <strong style="color:#fff">${escapeHtml(focusEl.value)}</strong> has been recorded. A confirmation copy applies to <span class="mono-unit" style="color:#83cfff">${escapeHtml(email)}</span>.
          </p>
          <button type="button" id="reset-inquiry-btn" class="btn btn-glass btn-sm" style="margin-top:1rem">
            Submit Another Inquiry
          </button>
        </div>
      </div>
    `;

    document.getElementById('reset-inquiry-btn')?.addEventListener('click', () => {
      nameEl.value = '';
      orgEl.value = '';
      emailEl.value = '';
      notesEl.value = '';
      successBox.hidden = true;
      form.hidden = false;
    });
  });
}

/* ---------- Bootstrap Application ---------- */
function init() {
  // Mobile menu toggle
  const mobileBtn = document.getElementById('mobile-menu-btn');
  const mobileDrawer = document.getElementById('mobile-drawer');
  mobileBtn?.addEventListener('click', () => {
    if (!mobileDrawer) return;
    const isOpen = !mobileDrawer.hidden;
    mobileDrawer.hidden = isOpen;
    mobileBtn.setAttribute('aria-expanded', String(!isOpen));
  });

  document.querySelectorAll('.mobile-nav-link').forEach((link) => {
    link.addEventListener('click', () => {
      if (mobileDrawer) mobileDrawer.hidden = true;
      mobileBtn?.setAttribute('aria-expanded', 'false');
    });
  });

  // Navigation buttons
  document.getElementById('nav-inquiry-btn')?.addEventListener('click', () => {
    scrollToSection('investor-inquiry');
  });
  document.getElementById('mobile-inquiry-btn')?.addEventListener('click', () => {
    if (mobileDrawer) mobileDrawer.hidden = true;
    scrollToSection('investor-inquiry');
  });
  document.getElementById('hero-explore-btn')?.addEventListener('click', () => {
    scrollToSection('holdings');
  });
  document.getElementById('hero-planner-btn')?.addEventListener('click', () => {
    scrollToSection('calculators');
  });

  // Telemetry switcher
  document.querySelectorAll('#telemetry-tabs [data-series]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const id = btn.getAttribute('data-series');
      if (id) {
        state.activeSeriesId = id;
        renderHeroTelemetry();
      }
    });
  });

  // Holdings filters
  document.querySelectorAll('#sector-tabs [data-sector]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const sector = btn.getAttribute('data-sector');
      if (sector) {
        state.sector = sector;
        syncSectorTabs();
        renderEntityGrid();
      }
    });
  });

  const searchInput = /** @type {HTMLInputElement | null} */ (document.getElementById('entity-search'));
  searchInput?.addEventListener('input', () => {
    state.searchQuery = searchInput.value;
    renderEntityGrid();
  });

  const sortSelect = /** @type {HTMLSelectElement | null} */ (document.getElementById('entity-sort'));
  sortSelect?.addEventListener('change', () => {
    state.sortBy = sortSelect.value;
    renderEntityGrid();
  });

  // Ledger sort headers
  document.querySelectorAll('[data-sort]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const key = btn.getAttribute('data-sort');
      if (!key) return;
      if (state.ledgerSortKey === key) {
        state.ledgerSortAsc = !state.ledgerSortAsc;
      } else {
        state.ledgerSortKey = key;
        state.ledgerSortAsc = false;
      }
      renderLedgerTable();
    });
  });

  // Allocator reset
  document.getElementById('reset-allocation-btn')?.addEventListener('click', resetAllocationDefaults);

  // Calculator mode tabs
  document.querySelectorAll('#calc-mode-tabs [data-mode]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const mode = btn.getAttribute('data-mode');
      if (mode !== 'emi' && mode !== 'sip') return;
      state.calcMode = mode;
      document.querySelectorAll('#calc-mode-tabs [data-mode]').forEach((t) => {
        const isCurrent = t.getAttribute('data-mode') === mode;
        t.classList.toggle('is-active', isCurrent && mode === 'emi');
        t.classList.toggle('is-active-orange', isCurrent && mode === 'sip');
        t.setAttribute('aria-selected', String(isCurrent));
      });
      renderCalculatorInputs();
      renderCalculatorOutputs();
    });
  });

  const toggleSchedBtn = document.getElementById('toggle-schedule-btn');
  toggleSchedBtn?.addEventListener('click', () => {
    state.showSchedule = !state.showSchedule;
    toggleSchedBtn.textContent = state.showSchedule
      ? 'Hide Annual Schedule'
      : 'View Annual Schedule';
    renderCalculatorOutputs();
  });

  document.getElementById('download-csv-btn')?.addEventListener('click', downloadScheduleCsv);

  // Drawer close listeners
  const backdrop = document.getElementById('entity-drawer-backdrop');
  backdrop?.addEventListener('click', (e) => {
    if (e.target === backdrop) closeEntityDrawer();
  });
  window.addEventListener('keydown', (e) => {
    if (e.key === 'Escape' && state.selectedEntityId) {
      closeEntityDrawer();
    }
  });

  // Initial render
  renderHeroTelemetry();
  renderKpiStrip();
  renderEntityGrid();
  renderLedgerTable();
  renderAllocator();
  renderCalculatorInputs();
  renderCalculatorOutputs();
  renderGovernance();
  initInquiryForm();
}

init();
