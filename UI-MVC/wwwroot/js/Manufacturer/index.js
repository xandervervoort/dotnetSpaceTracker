const tableBody = document.getElementById('manufacturersTableBody');
const refreshBtn = document.getElementById('refreshButton');

async function loadManufacturers() {
    const response = await fetch('/api/manufacturers',
        {
            headers: {"Accept": "application/json"}
        });
    
    if (response.status === 200) {
        const manufacturers = await response.json();
        
        tableBody.innerHTML = '';
        for (const manufacturer of manufacturers) {
            tableBody.innerHTML += `
                <tr>
                    <td>${manufacturer.name}</td>
                    <td>${manufacturer.abbreviation || "unknown"}</td>
                    <td>${manufacturer.owner}</td>
                    <td>${formatIsoToDMY(manufacturer.foundingDate)}</td>
                </tr>
            `
        }
    }
}

loadManufacturers();
refreshBtn.addEventListener('click', () => {loadManufacturers()})
