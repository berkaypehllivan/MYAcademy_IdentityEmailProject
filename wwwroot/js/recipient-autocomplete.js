(function () {
  function debounce(fn, delay) {
    let timer = null;
    return function (...args) {
      clearTimeout(timer);
      timer = setTimeout(() => fn.apply(this, args), delay);
    };
  }

  function getInitials(fullName) {
    const parts = (fullName || "").trim().split(" ").filter(Boolean);
    if (parts.length >= 2) return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
    if (parts.length === 1) return parts[0].substring(0, 2).toUpperCase();
    return "?";
  }

  function createDropdown(input) {
    const dropdown = document.createElement("div");
    dropdown.className = "recipient-suggestions";
    dropdown.style.display = "none";
    input.insertAdjacentElement("afterend", dropdown);
    return dropdown;
  }

  function renderSuggestions(dropdown, items, onSelect) {
    dropdown.innerHTML = "";
    if (items.length === 0) {
      dropdown.style.display = "none";
      return;
    }

    items.forEach((item) => {
      const row = document.createElement("div");
      row.className = "recipient-suggestion-item";

      const avatar = item.imageUrl
        ? `<img src="${item.imageUrl}" alt="" class="recipient-suggestion-avatar" />`
        : `<span class="recipient-suggestion-avatar recipient-suggestion-initials">${getInitials(item.fullName)}</span>`;

      row.innerHTML = `
                ${avatar}
                <div class="recipient-suggestion-text">
                    <div class="recipient-suggestion-name">${item.fullName}</div>
                    <div class="recipient-suggestion-email">${item.email}</div>
                </div>
            `;

      // mousedown: input'un blur event'i click'ten önce tetiklenip
      // dropdown'ı kapatmasın diye
      row.addEventListener("mousedown", (e) => {
        e.preventDefault();
        onSelect(item.email);
        dropdown.style.display = "none";
      });

      dropdown.appendChild(row);
    });

    dropdown.style.display = "block";
  }

  window.initRecipientAutocomplete = function (inputEl, searchUrl) {
    if (!inputEl) return;

    const dropdown = createDropdown(inputEl);
    let activeIndex = -1;
    let currentItems = [];

    const fetchSuggestions = debounce(async (term) => {
      if (!term) {
        dropdown.style.display = "none";
        return;
      }

      try {
        const response = await fetch(`${searchUrl}?term=${encodeURIComponent(term)}`);
        if (!response.ok) return;
        currentItems = await response.json();
        activeIndex = -1;
        renderSuggestions(dropdown, currentItems, (email) => {
          inputEl.value = email;
          inputEl.focus();
        });
      } catch {
        dropdown.style.display = "none";
      }
    }, 300);

    inputEl.addEventListener("input", () => fetchSuggestions(inputEl.value.trim()));

    inputEl.addEventListener("keydown", (e) => {
      const items = dropdown.querySelectorAll(".recipient-suggestion-item");
      if (dropdown.style.display === "none" || items.length === 0) return;

      if (e.key === "ArrowDown") {
        e.preventDefault();
        activeIndex = Math.min(activeIndex + 1, items.length - 1);
        updateActive(items);
      } else if (e.key === "ArrowUp") {
        e.preventDefault();
        activeIndex = Math.max(activeIndex - 1, 0);
        updateActive(items);
      } else if (e.key === "Enter") {
        if (activeIndex >= 0 && currentItems[activeIndex]) {
          e.preventDefault();
          inputEl.value = currentItems[activeIndex].email;
          dropdown.style.display = "none";
        }
      } else if (e.key === "Escape") {
        dropdown.style.display = "none";
      }
    });

    function updateActive(items) {
      items.forEach((el, i) => el.classList.toggle("is-active", i === activeIndex));
      items[activeIndex]?.scrollIntoView({block: "nearest"});
    }

    document.addEventListener("click", (e) => {
      if (e.target !== inputEl && !dropdown.contains(e.target)) {
        dropdown.style.display = "none";
      }
    });
  };
})();
