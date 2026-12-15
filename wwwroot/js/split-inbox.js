(function () {
  const workspace = document.getElementById("splitMailWorkspace");
  if (!workspace) return;

  console.log("[inbox] script başladı");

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
    console.log("[inbox] postForm", url, data);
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
    console.log("[inbox] openMail", d.id);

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

      if (d.categories) {
          let categories = [];
          try { categories = JSON.parse(d.categories); } catch { categories = []; }

          if (categories.length > 0) {
              el("detailLabelsRow").hidden = false;
              el("detailLabelsRow").innerHTML = categories.map(c =>
                  `<span class="split-label-pill" style="--chip-color:${c.color || "#64748B"}">
         <span class="split-label-dot"></span>${c.name}
       </span>`
              ).join("");
          } else {
              el("detailLabelsRow").hidden = true;
              el("detailLabelsRow").innerHTML = "";
          }
      } else {
          el("detailLabelsRow").hidden = true;
      }

      let tags = [];
      try { tags = JSON.parse(d.tags || "[]"); } catch { tags = []; }

      el("detailTagsRow").innerHTML = tags.map(t =>
          `<span class="split-label-pill" style="--chip-color:${t.color || "#64748B"}">
       <span class="split-label-dot"></span>${t.name}
     </span>`
      ).join("");

      document.querySelectorAll('.tag-picker-checkbox').forEach(cb => {
          cb.checked = tags.some(t => String(t.id) === cb.dataset.tagId);
      });



    const tpl = el(`mail-body-tpl-${d.id}`);
    el("detailBody").innerHTML = tpl ? tpl.innerHTML : "";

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
      postForm("/MessageActions/MarkRead", {id: d.id}).catch(() => {});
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

  const initial = document.querySelector(".split-mail-item.is-active");
  if (initial) openMail(initial, false);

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
    document.querySelectorAll('.tag-picker-checkbox').forEach(cb => {
        cb.addEventListener('change', function () {
            if (!activeId) return;
            const tagId = this.dataset.tagId;
            const fd = new FormData();
            fd.append('messageId', activeId);
            fd.append('tagId', tagId);
            if (token()) fd.append('__RequestVerificationToken', token());

            fetch('/Tag/ToggleTag', { method: 'POST', body: fd })
                .then(r => r.json())
                .then(res => {
                    if (!res.success) {
                        this.checked = !this.checked;
                        return;
                    }
                    const item = getItem(activeId);
                    let currentTags = [];
                    try { currentTags = JSON.parse(item.dataset.tags || "[]"); } catch { currentTags = []; }

                    if (res.tagged) {
                        const label = this.closest('.tag-picker-item').textContent.trim();
                        const colorEl = this.nextElementSibling;
                        const color = colorEl?.style.getPropertyValue('--chip-color') || '#64748B';
                        currentTags.push({ id: Number(tagId), name: label, color });
                    } else {
                        currentTags = currentTags.filter(t => String(t.id) !== tagId);
                    }

                    item.dataset.tags = JSON.stringify(currentTags);
                    el("detailTagsRow").innerHTML = currentTags.map(t =>
                        `<span class="split-label-pill" style="--chip-color:${t.color || "#64748B"}">
                       <span class="split-label-dot"></span>${t.name}
                     </span>`
                    ).join("");
                })
                .catch(() => { this.checked = !this.checked; });
        });
    });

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
      postForm(nextRead ? "/MessageActions/MarkRead" : "/MessageActions/MarkUnRead", {id: activeId}).catch(() => {});
  });

  el("detailCloseBtn")?.addEventListener("click", closeMail);
  el("mobileBackBtn")?.addEventListener("click", closeMail);

    const openReply = () => {
    resetCategoryChips('replyCategoryChips');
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

  function submitDelete(ids) {
    if (!ids.length) return;
    console.log("[inbox] submitDelete", ids);
    const container = el("bulkDeleteInputs");
    container.innerHTML = ids.map((id) => `<input type="hidden" name="ids" value="${id}">`).join("");
    window.confirmAndSubmit(el("bulkDeleteForm"), {
      title: ids.length === 1 ? "Mesajı sil" : "Mesajları sil",
      text: ids.length === 1 ? "Bu mesaj çöp kutusuna taşınacak." : `Seçili ${ids.length} mesaj çöp kutusuna taşınacak.`,
      confirmLabel: "Çöp Kutusuna Taşı",
    });
    }



  el("detailDeleteBtn")?.addEventListener("click", () => activeId && submitDelete([activeId]));

  const {getSelectedIds} = initMailSelection();

  el("bulkDeleteBtn")?.addEventListener("click", () => submitDelete(getSelectedIds()));
  el("bulkReadBtn")?.addEventListener("click", () => {
    getSelectedIds().forEach((id) => {
      syncRead(id, true);
        postForm("/MessageActions/MarkRead", {id}).catch(() => {});
    });
  });
  el("bulkUnreadBtn")?.addEventListener("click", () => {
    getSelectedIds().forEach((id) => {
      syncRead(id, false);
        postForm("/MessageActions/MarkUnRead", {id}).catch(() => {});
    });
  });

  console.log("[inbox] script kurulumu tamamlandı");
})();
