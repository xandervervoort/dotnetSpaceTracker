const tableBody = document.getElementById('PlanetDetailsTableBody');
const form = document.getElementById("SatelliteAddForm");

async function loadSatellites() {
    const params = new URLSearchParams(window.location.search);
    const planetId = Number(params.get("planetId"));
    if (!planetId) return;
    
    const response = await fetch(`/api/Planets/${planetId}/satellites`,
        {
            headers: {"Accept": "application/json"}
        });

    if (response.status === 200) {
        const satellites = await response.json();

        tableBody.innerHTML = '';
        for (const sat of satellites) {
            tableBody.innerHTML += `
                <tr>
                    <td>${sat.name}</td>
                    <td>${sat.isOperational}</td>
                    <td>${formatIsoToDMY(sat.launchDate)}</td>
                    <td>${sat.orbitPeriod || "unknown"}</td>
                </tr>
            `
        }
    }
}

async function loadAllSatellitesIntoSelect() {
    const select = document.getElementById("SatelliteSelect");
    const response = await fetch(`/api/Satellites`,
        {
            headers: {"Accept": "application/json"}
        });
    
    if (response.status === 204) {
        select.innerHTML = `<option value="" selected disabled>Satellites not found</option>`;
        return;
    }
    
    if (response.ok) {
        const items = await response.json();
        
        select.innerHTML = `<option value="" selected disabled>Choose a satellite</option>` +
        items.map(item => `<option value="${item.satelliteId}">${item.name}</option>`).join('');
    }
}

async function addObservations() {
    const params = new URLSearchParams(window.location.search);
    const planetId = Number(params.get("planetId"));
    if (!planetId) return;
    
    const fd = new FormData(form);
    const satelliteId = fd.get("SatelliteId");
    const observationDate = fd.get("ObservationDate");
    const priority = Number(fd.get("Priority"));
    const observationType = Number(fd.get("ObservationType"));
    
    
    if (!planetId || !satelliteId || !observationDate || !priority || !observationType) return;
    
    const body = {
        observationDate,
        priority,
        observationType
    };
    
    try {
        const response = await fetch(`/api/Planets/${planetId}/satellites/${satelliteId}/observations`,
        {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(body)
        });
        
        if (response.status === 201) {
            const created = await response.json();
            loadSatellites();
        }
    } catch (err) {
        console.error(err);
    }
}

form.addEventListener("submit", (e) => {
    e.preventDefault();
    addObservations();
})

loadSatellites();
loadAllSatellitesIntoSelect()
