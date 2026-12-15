function initMailSelection() {
  const selectAllCheckbox = document.getElementById("selectAll");
  const bulkActionsGroup = document.getElementById("bulkActionsGroup");
  const selectionInfo = document.getElementById("selectionInfo");

  console.log("[mailbox-selection] init çağrıldı", {
    selectAllVarMi: !!selectAllCheckbox,
    bulkActionsGroupVarMi: !!bulkActionsGroup,
    selectionInfoVarMi: !!selectionInfo,
  });

  if (!selectAllCheckbox || !bulkActionsGroup || !selectionInfo) {
    console.warn("[mailbox-selection] gerekli elementler sayfada yok, init iptal edildi");
    return {
      getCheckboxes: () => [],
      getSelectedIds: () => [],
      updateSelectionUi: () => {},
    };
  }

  const getCheckboxes = () => Array.from(document.querySelectorAll(".mail-check"));
  const getSelectedIds = () =>
    getCheckboxes()
      .filter((cb) => cb.checked)
      .map((cb) => cb.value);

  function updateSelectionUi() {
    const checkboxes = getCheckboxes();
    const selected = getSelectedIds();

    console.log("[mailbox-selection] updateSelectionUi çalıştı", {
      toplamCheckbox: checkboxes.length,
      seciliSayisi: selected.length,
      seciliIdler: selected,
    });

    bulkActionsGroup.hidden = selected.length === 0;
    selectionInfo.textContent = selected.length > 0 ? `${selected.length} seçili` : "";

    checkboxes.forEach((cb) => {
      const item = cb.closest(".split-mail-item");
      if (item) item.classList.toggle("is-selected", cb.checked);
    });

    const total = checkboxes.length;
    selectAllCheckbox.checked = total > 0 && selected.length === total;
    selectAllCheckbox.indeterminate = selected.length > 0 && selected.length < total;

    console.log("[mailbox-selection] selectAll senkronlandı", {
      checked: selectAllCheckbox.checked,
      indeterminate: selectAllCheckbox.indeterminate,
    });
  }

  getCheckboxes().forEach((cb) => {
    cb.addEventListener("change", function () {
      console.log("[mailbox-selection] tekil checkbox değişti", {id: cb.value, checked: cb.checked});
      updateSelectionUi();
    });
  });

  selectAllCheckbox.addEventListener("change", function () {
    const checkboxes = getCheckboxes();
    const allCurrentlyChecked = checkboxes.length > 0 && checkboxes.every((cb) => cb.checked);
    const newState = !allCurrentlyChecked;

    console.log("[mailbox-selection] selectAll tıklandı", {
      tiklamaOncesiHepsiSeciliMi: allCurrentlyChecked,
      yeniDurum: newState,
    });

    checkboxes.forEach((cb) => {
      cb.checked = newState;
    });
    updateSelectionUi();
  });

  // Sayfa ilk yüklendiğinde de durumu senkronla
  updateSelectionUi();

  return {getCheckboxes, getSelectedIds, updateSelectionUi};
}

function resetCategoryChips(containerId) {
    document.querySelectorAll(`#${containerId} input[type="checkbox"]`).forEach((cb) => {
        cb.checked = false;
    });
}

function presetCategoryChips(containerId, categories) {
    const ids = new Set((categories || []).map((c) => String(c.id)));
    document.querySelectorAll(`#${containerId} input[type="checkbox"]`).forEach((cb) => {
        cb.checked = ids.has(cb.value);
    });
}