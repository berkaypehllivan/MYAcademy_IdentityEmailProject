(function () {
  const workspace = document.getElementById("splitMailWorkspace");
  if (!workspace) return;

  const mailItems = Array.from(document.querySelectorAll(".split-mail-item"));
  const detailPlaceholder = document.getElementById("detailPlaceholder");
  const detailView = document.getElementById("detailView");

  const el = (id) => document.getElementById(id);
  const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
  const getItem = (id) => mailItems.find((x) => x.dataset.id === String(id));

  let activeId = null;

  function postForm(url, data) {
    const fd = new FormData();
    Object.entries(data).forEach(([k, v]) => fd.append(k, v));
    if (token()) fd.append("__RequestVerificationToken", token());
    return fetch(url, {method: "POST", body: fd});
  }

  function syncStar(id, isStarred) {
    const item = getItem(id);
    if (item) {
      item.dataset.starred = String(isStarred);
      item.querySelector(".split-item-star i").className = isStarred ? "bi bi-star-fill" : "bi bi-star";
    }
    if (String(activeId) === String(id)) {
      el("detailToggleStarBtn").classList.toggle("is-starred", isStarred);
      el("detailStarIcon").className = isStarred ? "bi bi-star-fill" : "bi bi-star";
      el("detailStarText").textContent = isStarred ? "Yıldızı kaldır" : "Yıldızla";
      el("detailStarredBadge").hidden = !isStarred;
    }
  }

  function syncRead(id, isRead) {
    const item = getItem(id);
    if (item) {
      item.dataset.read = String(isRead);
      const dot = item.querySelector(".split-unread-dot");
      if (dot) dot.hidden = isRead;
    }
    if (String(activeId) === String(id)) {
      el("detailReadIcon").className = isRead ? "bi bi-envelope" : "bi bi-envelope-open";
      el("detailReadText").textContent = isRead ? "Okunmadı olarak işaretle" : "Okundu olarak işaretle";
    }
    const unread = mailItems.filter((x) => x.dataset.read === "false").length;
    const badge = el("unreadBadge");
    if (badge) {
      badge.textContent = unread;
      badge.hidden = unread === 0;
    }
  }

  function openMail(item, autoRead = true) {
    if (!item) return;
    const d = item.dataset;
    activeId = d.id;

    mailItems.forEach((x) => x.classList.toggle("is-active", x === item));
    workspace.classList.add("has-active-mail");
    detailPlaceholder.hidden = true;
    detailView.hidden = false;

    el("detailSubject").textContent = d.subject || "(Konu yok)";
    el("detailSenderName").textContent = d.sender || "";
    el("detailSenderEmail").textContent = d.email ? `<${d.email}>` : "";
    el("detailDate").textContent = d.date || "";
    el("detailAvatar").className = `split-detail-avatar ${d.avatarClass || "avatar-sage"}`;
    el("detailAvatar").textContent = d.initials || "?";

    if (d.category) {
      el("detailLabelsRow").hidden = false;
      el("detailCategoryChip").className = `split-label-pill ${d.labelClass || "label-work"}`;
      el("detailCategoryText").textContent = d.category;
    } else {
      el("detailLabelsRow").hidden = true;
    }

    const tpl = el(`mail-body-tpl-${d.id}`);
    el("detailBody").innerHTML = tpl ? tpl.innerHTML : "";

    // Yanıt ve İlet formlarını aktif mesaja göre güncelle
    el("inlineReplyComposer")?.classList.remove("show");
    el("detailQuickFooter")?.classList.remove("is-hidden");
    if (el("replyOriginalMessageId")) el("replyOriginalMessageId").value = d.id;
    if (el("replyToDisplay")) el("replyToDisplay").textContent = `${d.sender} <${d.email}>`;
    if (el("replyTextarea")) el("replyTextarea").value = "";

    if (el("forwardOriginalMessageId")) el("forwardOriginalMessageId").value = d.id;
    if (el("forwardPreviewSubject")) el("forwardPreviewSubject").textContent = d.subject || "(Konu yok)";
    if (el("forwardPreviewMeta")) el("forwardPreviewMeta").textContent = `${d.sender} — ${d.date}`;

    syncStar(d.id, d.starred === "true");
    if (autoRead && d.read === "false") {
      syncRead(d.id, true);
      postForm("/Message/MarkRead", {id: d.id}).catch(() => {});
    } else {
      syncRead(d.id, d.read === "true");
    }
  }

  function closeMail() {
    activeId = null;
    mailItems.forEach((x) => x.classList.remove("is-active"));
    workspace.classList.remove("has-active-mail");
    detailView.hidden = true;
    detailPlaceholder.hidden = false;
  }

  // Başlangıçta ilk mesajı yükle
  const initial = document.querySelector(".split-mail-item.is-active");
  if (initial) openMail(initial, false);

  // Liste olayları
  mailItems.forEach((item) => {
    item.addEventListener("click", (e) => {
      if (e.target.closest(".split-item-check, .mail-check, .split-item-star")) return;
      openMail(item, true);
    });
  });

  document.querySelectorAll(".split-item-star").forEach((btn) => {
    btn.addEventListener("click", (e) => {
      e.stopPropagation();
      postForm("/MessageActions/ToggleStar", {id: btn.dataset.id})
        .then((r) => r.json())
        .then((res) => syncStar(btn.dataset.id, !!res.isStarred));
    });
  });

  // Sağ panel butonları
  el("detailToggleStarBtn")?.addEventListener("click", () => {
    if (!activeId) return;
    postForm("/MessageActions/ToggleStar", {id: activeId})
      .then((r) => r.json())
      .then((res) => syncStar(activeId, !!res.isStarred));
  });

  el("detailToggleReadBtn")?.addEventListener("click", () => {
    if (!activeId) return;
    const nextRead = getItem(activeId)?.dataset.read !== "true";
    syncRead(activeId, nextRead);
    postForm(nextRead ? "/Message/MarkRead" : "/Message/MarkUnRead", {id: activeId}).catch(() => {});
  });

  el("detailCloseBtn")?.addEventListener("click", closeMail);
  el("mobileBackBtn")?.addEventListener("click", closeMail);

  const openReply = () => {
    el("detailQuickFooter")?.classList.add("is-hidden");
    el("inlineReplyComposer")?.classList.add("show");
    el("replyTextarea")?.focus();
  };
  el("detailReplyTopBtn")?.addEventListener("click", openReply);
  el("quickReplyBtn")?.addEventListener("click", openReply);
  el("cancelReplyBtn")?.addEventListener("click", () => {
    el("inlineReplyComposer")?.classList.remove("show");
    el("detailQuickFooter")?.classList.remove("is-hidden");
  });

  // Silme & Toplu Seçim
  function submitDelete(ids) {
    if (!ids.length) return;
    const container = el("bulkDeleteInputs");
    container.innerHTML = ids.map((id) => `<input type="hidden" name="ids" value="${id}">`).join("");
    window.confirmAndSubmit(el("bulkDeleteForm"), {
      title: ids.length === 1 ? "Mesajı sil" : "Mesajları sil",
      text: ids.length === 1 ? "Bu mesaj çöp kutusuna taşınacak." : `Seçili ${ids.length} mesaj çöp kutusuna taşınacak.`,
      confirmLabel: "Çöp Kutusuna Taşı",
    });
  }

  el("detailDeleteBtn")?.addEventListener("click", () => activeId && submitDelete([activeId]));

  const checkboxes = Array.from(document.querySelectorAll(".mail-check"));
  const selectedIds = () => checkboxes.filter((cb) => cb.checked).map((cb) => cb.value);

  function updateBulkUi() {
    const ids = selectedIds();
    el("bulkActionsGroup").hidden = ids.length === 0;
    el("selectionInfo").textContent = ids.length ? `${ids.length} seçili` : "";
    mailItems.forEach((x) => x.classList.toggle("is-selected", !!x.querySelector(".mail-check")?.checked));
  }

  checkboxes.forEach((cb) => cb.addEventListener("change", updateBulkUi));
  el("selectAll")?.addEventListener("change", (e) => {
    checkboxes.forEach((cb) => {
      cb.checked = e.target.checked;
    });
    updateBulkUi();
  });

  el("bulkDeleteBtn")?.addEventListener("click", () => submitDelete(selectedIds()));
  el("bulkReadBtn")?.addEventListener("click", () => {
    selectedIds().forEach((id) => {
      syncRead(id, true);
      postForm("/Message/MarkRead", {id}).catch(() => {});
    });
  });
  el("bulkUnreadBtn")?.addEventListener("click", () => {
    selectedIds().forEach((id) => {
      syncRead(id, false);
      postForm("/Message/MarkUnRead", {id}).catch(() => {});
    });
  });
})();
