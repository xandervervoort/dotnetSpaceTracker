document.addEventListener("DOMContentLoaded", () => {
    const root = document.getElementById("operational-status");
    if (!root) return;
    
    const checkbox = root.querySelector(".js-operational-switch");
    const label = root.querySelector(".js-operational-label");
    if (!label || !checkbox) return;

    const updateStatus = () => {
        label.textContent = checkbox.checked  ? "Operational" : "inactive";
    }

    checkbox.addEventListener("change", updateStatus);
    updateStatus();
})

