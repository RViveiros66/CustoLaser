(() => {
    // =========================
    // Elementos principais (modo)
    // =========================
    const rExistente = document.getElementById("modoExistente");
    const rNovo = document.getElementById("modoNovo");
    const blocoExistente = document.getElementById("blocoExistente");
    const blocoNovo = document.getElementById("blocoNovo");

    // Botão calcular + hint
    const btnCalcular = document.getElementById("btnCalcular");
    const calcularHint = document.getElementById("calcularHint");

    // Produto existente
    const selProduto = document.getElementById("ProdutoId");

    // Produto novo
    const tempoCorte = document.getElementById("TempoCorte");
    const containerNovoItens = document.getElementById("novo-itens");

    // =========================
    // Helpers de modo + toggle
    // =========================
    const isModoNovo = () => rNovo && rNovo.checked;

    function toggleModo() {
        const novo = isModoNovo();
        if (blocoExistente) blocoExistente.style.display = novo ? "none" : "";
        if (blocoNovo) blocoNovo.style.display = novo ? "" : "none";
        updateButton(); // ✅ recalcula estado do botão quando troca modo
    }

    if (rExistente) rExistente.addEventListener("change", toggleModo);
    if (rNovo) rNovo.addEventListener("change", toggleModo);
    toggleModo();

    // =========================
    // Dados para unidade (NOVO)
    // =========================
    const dataEl = document.getElementById("orcamento-data");
    const allUnits = dataEl ? JSON.parse(dataEl.dataset.allUnits || "[]") : [];
    const unitToGrandeza = dataEl ? JSON.parse(dataEl.dataset.unitToGrandeza || "{}") : {};

    const rebuildUnidadesForRow = (rowEl) => {
        const insumoSelect = rowEl.querySelector(".insumoSelect");
        const unidadeSelect = rowEl.querySelector(".unidadeSelect");
        if (!insumoSelect || !unidadeSelect) return;

        const opt = insumoSelect.options[insumoSelect.selectedIndex];
        unidadeSelect.innerHTML = "";

        if (!opt || !opt.value) {
            unidadeSelect.disabled = true;
            return;
        }

        const baseUnit = opt.getAttribute("data-unidade-base") || "";
        let grandeza = opt.getAttribute("data-grandeza") || "";

        if (!grandeza && baseUnit) grandeza = unitToGrandeza[baseUnit] || "";

        if (!baseUnit) {
            unidadeSelect.disabled = true;
            return;
        }

        // ✅ Contagem: trava na unidade base, MAS mantém habilitado para enviar no POST
        if (grandeza === "Contagem") {
            const o = document.createElement("option");
            o.value = baseUnit;
            o.textContent = baseUnit;
            o.selected = true;
            unidadeSelect.appendChild(o);
            unidadeSelect.disabled = false;
            return;
        }

        unidadeSelect.disabled = false;

        for (const u of allUnits) {
            if (unitToGrandeza[u] !== grandeza) continue;
            const o = document.createElement("option");
            o.value = u;
            o.textContent = u;
            if (u === baseUnit) o.selected = true;
            unidadeSelect.appendChild(o);
        }

        // fallback: se não montou nada, trava na base
        if (unidadeSelect.options.length === 0) {
            const o = document.createElement("option");
            o.value = baseUnit;
            o.textContent = baseUnit;
            o.selected = true;
            unidadeSelect.appendChild(o);
            unidadeSelect.disabled = true;
        }
    };

    // =========================
    // Template de opções de insumo (NOVO)
    // =========================
    const buildInsumoOptions = () => {
        const tpl = document.getElementById("insumoTemplate");
        if (!tpl) return "";
        const opts = Array.from(tpl.options).slice(1); // pula "-- selecione --"

        return opts
            .map((o) => {
                const val = o.value || "";
                const base = o.getAttribute("data-unidade-base") || "";
                const gr = o.getAttribute("data-grandeza") || "";
                const txt = o.textContent || "";
                return `<option value="${val}" data-unidade-base="${base}" data-grandeza="${gr}">${txt}</option>`;
            })
            .join("");
    };

    // =========================
    // Reindex (quando remove linha)
    // =========================
    const reindexRows = () => {
        const rows = document.querySelectorAll("#novo-itens .novo-item");
        rows.forEach((row, idx) => {
            row.querySelectorAll("input, select").forEach((el) => {
                if (!el.name) return;
                el.name = el.name.replace(/NovoProduto\.Itens\[\d+\]/g, `NovoProduto.Itens[${idx}]`);
            });
        });
    };

    // =========================
    // Wire de uma linha do NOVO
    // =========================
    const wireRow = (row) => {
        const insumoSelect = row.querySelector(".insumoSelect");
        if (insumoSelect) {
            insumoSelect.addEventListener("change", () => {
                rebuildUnidadesForRow(row);
                updateButton();
            });
        }

        // rebuild inicial
        rebuildUnidadesForRow(row);

        // input/change dentro da linha afeta validação
        row.querySelectorAll("input, select").forEach((el) => {
            el.addEventListener("input", updateButton);
            el.addEventListener("change", updateButton);
        });

        const btnRemover = row.querySelector(".btnRemoverLinha");
        if (btnRemover) {
            btnRemover.addEventListener("click", () => {
                const container = document.getElementById("novo-itens");
                if (!container) return;
                if (container.querySelectorAll(".novo-item").length <= 1) return; // mantém 1
                row.remove();
                reindexRows();
                updateButton();
            });
        }
    };

    // Inicializa linhas já renderizadas
    document.querySelectorAll("#novo-itens .novo-item").forEach(wireRow);

    // =========================
    // Botão: adicionar linha (NOVO)
    // =========================
    const btnAdd = document.getElementById("btnAddLinha");
    if (btnAdd) {
        btnAdd.addEventListener("click", () => {
            const container = document.getElementById("novo-itens");
            if (!container) return;

            const idx = container.querySelectorAll(".novo-item").length;

            const div = document.createElement("div");
            div.className = "novo-item";
            div.style.cssText = "margin-bottom:10px; padding:10px; border:1px dashed #bbb;";

            div.innerHTML = `
        <div style="margin-bottom:8px;">
          <label>Insumo</label><br />
          <select class="insumoSelect" name="NovoProduto.Itens[${idx}].SupplyId">
            <option value="">-- selecione --</option>
            ${buildInsumoOptions()}
          </select>
        </div>

        <div style="margin-bottom:8px;">
          <label>Quantidade</label><br />
          <input type="number" step="0.0001" name="NovoProduto.Itens[${idx}].Quantidade" />
        </div>

        <div style="margin-bottom:8px;">
          <label>Unidade (da quantidade digitada)</label><br />
          <select class="unidadeSelect" name="NovoProduto.Itens[${idx}].UnidadeMedida"></select>
          <div style="font-size:12px; opacity:.8; margin-top:4px;">
            O sistema converte para a unidade base do insumo ao calcular.
            Para itens de contagem, a unidade fica travada.
          </div>
        </div>

        <button type="button" class="btnRemoverLinha">Remover linha</button>
      `;

            container.appendChild(div);
            wireRow(div);
            updateButton();
        });
    }

    // =========================
    // Botão: limpar rascunho (NOVO)
    // =========================
    const btnLimparNovo = document.getElementById("btnLimparNovo");
    if (btnLimparNovo) {
        btnLimparNovo.addEventListener("click", () => {
            const nome = document.querySelector('input[name="NovoProduto.NomeProduto"]');
            const tempo = document.querySelector('input[name="NovoProduto.TempoCortePadraoMinutos"]');
            if (nome) nome.value = "";
            if (tempo) tempo.value = "";

            const container = document.getElementById("novo-itens");
            if (!container) return;

            container.innerHTML = "";

            // recria 1 linha
            if (btnAdd) btnAdd.click();

            updateButton();
        });
    }

    // =========================
    // Validação do botão Calcular
    // =========================
    const parseDecimalBR = (v) => {
        const s = (v || "").toString().trim().replace(",", ".");
        const n = parseFloat(s);
        return Number.isNaN(n) ? null : n;
    };

    const readTriplet = (namePrefix) => {
        // Quantidades[0..2] / Margens[0..2]
        const vals = [];
        for (let i = 0; i < 3; i++) {
            const el = document.querySelector(`[name="${namePrefix}[${i}]"]`);
            if (!el) continue;
            const n = parseDecimalBR(el.value);
            if (n !== null && n > 0) vals.push(n);
        }
        return vals;
    };

    const qtdMargemReasons = () => {
        const reasons = [];
        const q = readTriplet("Quantidades");
        const m = readTriplet("Margens");

        if (q.length === 0) reasons.push("Informe pelo menos 1 quantidade (maior que zero).");
        if (m.length === 0) reasons.push("Informe pelo menos 1 margem (maior que zero).");

        return reasons;
    };

    const existenteReasons = () => {
        const reasons = [];
        if (!selProduto) {
            reasons.push("Selecione um produto existente.");
            return reasons;
        }
        const v = (selProduto.value || "").trim();
        if (v === "" || Number.isNaN(parseInt(v, 10)) || parseInt(v, 10) <= 0) {
            reasons.push("Selecione um produto existente.");
        }
        return reasons;
    };

    const novoReasons = () => {
        const reasons = [];

        const t = tempoCorte ? parseDecimalBR(tempoCorte.value) : null;
        if (t === null || t <= 0) {
            reasons.push("Informe o tempo de corte (min) maior que zero.");
        }

        if (!containerNovoItens) {
            reasons.push("Inclua pelo menos 1 insumo.");
            return reasons;
        }

        const rows = containerNovoItens.querySelectorAll(".novo-item");
        if (!rows || rows.length === 0) {
            reasons.push("Inclua pelo menos 1 insumo.");
            return reasons;
        }

        let hasValidLine = false;

        for (const row of rows) {
            const selInsumo = row.querySelector('select[name*=".SupplyId"]');
            const inpQtd = row.querySelector('input[name*=".Quantidade"]');
            const selUn = row.querySelector('select[name*=".UnidadeMedida"]');

            const insumoId = selInsumo ? parseInt((selInsumo.value || "0"), 10) : 0;
            const qtd = inpQtd ? parseDecimalBR(inpQtd.value) : null;
            const un = selUn ? (selUn.value || "").trim() : "";

            if (insumoId > 0 || (qtd !== null && qtd > 0) || un !== "") {
                // linha “mexida” — valida completa
                if (!(insumoId > 0)) reasons.push("Selecione o insumo em pelo menos 1 linha.");
                if (!(qtd !== null && qtd > 0)) reasons.push("Informe a quantidade (>0) em pelo menos 1 linha.");
                if (un === "") reasons.push("Selecione a unidade do insumo em pelo menos 1 linha.");
            }

            if (insumoId > 0 && qtd !== null && qtd > 0 && un !== "") {
                hasValidLine = true;
            }
        }

        if (!hasValidLine) {
            reasons.push("No mínimo 1 linha deve ter: Insumo + Quantidade (>0) + Unidade.");
        }

        // remove duplicados mantendo ordem
        return [...new Set(reasons)];
    };

    // ========================================
    // Validar e atualizar o botão Calcular
    // ========================================
    const updateButton = () => {
        if (!btnCalcular) return;

        const reasons = [];

        // sempre precisa ter quantidade + margem
        reasons.push(...qtdMargemReasons());

        // depois valida o modo
        if (isModoNovo()) {
            reasons.push(...novoReasons());
        } else {
            reasons.push(...existenteReasons());
        }

        const disabled = reasons.length > 0;
        btnCalcular.disabled = disabled;

        if (disabled) {
            // mostra o primeiro motivo (mais simples e objetivo)
            setHint(reasons[0]);
        } else {
            setHint("Tudo certo — você já pode calcular.");
        }
    };

    // listeners globais
    document.addEventListener("input", updateButton);
    document.addEventListener("change", updateButton);

    // inicial
    updateButton();
})();



