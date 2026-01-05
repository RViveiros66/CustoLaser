(() => {
    const dataEl = document.getElementById("composicao-data");
    if (!dataEl) return;

    const allUnits = JSON.parse(dataEl.dataset.allUnits || "[]");
    const unitToGrandeza = JSON.parse(dataEl.dataset.unitToGrandeza || "{}");

    const insumoSelect = document.getElementById("InsumoId");
    const unidadeSelect = document.getElementById("UnidadeMedidaCreate");
    if (!insumoSelect || !unidadeSelect) return;

    function rebuildUnidades() {
        const opt = insumoSelect.options[insumoSelect.selectedIndex];
        if (!opt) return;

        const baseUnit = opt.getAttribute("data-unidade-base") || "";
        let grandeza = opt.getAttribute("data-grandeza") || "";

        if (!grandeza && baseUnit) {
            grandeza = unitToGrandeza[baseUnit] || "";
        }

        unidadeSelect.innerHTML = "";

        if (!baseUnit) {
            unidadeSelect.appendChild(new Option("", ""));
            return;
        }

        // ✅ Contagem: 1 opção só, mas NÃO desabilita (pra garantir que poste)
        if (grandeza === "Contagem") {
            unidadeSelect.appendChild(new Option(baseUnit, baseUnit, true, true));
            return;
        }

        // Massa/Volume/Comprimento: filtra por grandeza
        for (const u of allUnits) {
            if (unitToGrandeza[u] !== grandeza) continue;
            unidadeSelect.appendChild(new Option(u, u, u === baseUnit, u === baseUnit));
        }

        // fallback final
        if (unidadeSelect.options.length === 0) {
            unidadeSelect.appendChild(new Option(baseUnit, baseUnit, true, true));
        }
    }

    insumoSelect.addEventListener("change", rebuildUnidades);
    document.addEventListener("DOMContentLoaded", rebuildUnidades);
    rebuildUnidades();
})();