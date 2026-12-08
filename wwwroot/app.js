async function ladeStatus() {
    const antwort = await fetch("/api/status");
    const status = await antwort.json();
    document.getElementById("level").textContent = status.level;
    document.getElementById("rang").textContent = status.rang;
    document.getElementById("fuellung").style.width = status.fortschritt + "%";
    document.getElementById("fortschritt-text").textContent = "Noch " + status.bisZumNaechstenLevel + " XP bis zum nächsten Level";
}

ladeStatus();

async function ladeLogbuch() {
    const antwort = await fetch("/api/aktivitaeten");
    const aktivitaeten = await antwort.json();
    document.getElementById("logbuch").replaceChildren();
    if (aktivitaeten.length === 0){
        const leer = document.createElement("li");
        leer.textContent = "Noch keine Einträge.";
        document.getElementById("logbuch").appendChild(leer);
        return;
    }
    for (let i = 0; i < aktivitaeten.length; i++) {
        const aktivitaet = aktivitaeten[i];
        const li = document.createElement("li");
        li.textContent = aktivitaet.bonusXp > 0
        ? `${aktivitaet.hobby} (+${aktivitaet.bonusXp} Bonus-XP) (${new Date(aktivitaet.datum).toLocaleDateString()}) `
        : `${aktivitaet.hobby} - ${aktivitaet.minuten} Min (${new Date(aktivitaet.datum).toLocaleDateString()}) `;

        const knopf = document.createElement("button");
        knopf.textContent = "Löschen";
        knopf.addEventListener("click", () => loeschen(i));

        li.appendChild(knopf);
        document.getElementById("logbuch").appendChild(li);
    }
}

ladeLogbuch();

async function eintragen() {
    const hobby = document.getElementById("hobby").value;
    const minuten = Number(document.getElementById("minuten").value);

    const antwort = await fetch("/api/aktivitaeten", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ hobby: hobby, minuten: minuten})
    });

    if (!antwort.ok) {
        const problem = await antwort.json();
        document.getElementById("fehler").textContent = problem.fehler;
        return;
    }
    document.getElementById("fehler").textContent = "";
    document.getElementById("hobby").value = "";
    document.getElementById("minuten").value = "";
    document.getElementById("hobby").focus();
    await ladeStatus();
    await ladeLogbuch();
    await ladeStatistik();
}

document.getElementById("speichern").addEventListener("click", eintragen);

async function loeschen(index) {
    await fetch("/api/aktivitaeten/" + index, {method: "DELETE"});
    await ladeStatus();
    await ladeLogbuch();
    await ladeStatistik();
}

for (const id of ["hobby", "minuten"]) {
    document.getElementById(id).addEventListener("keydown", (event) =>{
        if (event.key ==="Enter"){
            eintragen();
        }
    });
}
async function ladeChallenge() {
    const antwort = await fetch("/api/challenge");
    const daten = await antwort.json();

    document.getElementById("challenge-text").textContent = daten.text;
    document.getElementById("challenge-xp").textContent = "+" + daten.bonusXp + "Bonus-XP";

    const knopf = document.getElementById("btn-challenge");
    if (daten.erledigt) {
        knopf.disabled = true;
        knopf.textContent = "Heute erledigt!";
    } else {
        knopf.disabled = false;
        knopf.textContent = "Geschafft!";
    }
}

async function challengeGeschafft() {
    const antwort = await fetch("/api/challenge/geschafft", { method: "POST"});
    const fehlerFeld = document.getElementById("fehler");

    if (!antwort.ok) {
        const fehlerDaten = await antwort.json();
        fehlerFeld.textContent = fehlerDaten.fehler;
        return;
    }

    fehlerFeld.textContent = "";
    await ladeChallenge();
    await ladeStatus();
    await ladeLogbuch();
}

document.getElementById("btn-challenge").addEventListener("click", challengeGeschafft);
ladeChallenge();

async function ladeStatistik() {
    const antwort = await fetch("/api/statistik");
    const daten = await antwort.json();

    document.getElementById("stat-minuten").textContent = daten.gesamtMinuten;
    document.getElementById("stat-top").textContent = daten.topMinuten > 0
        ? `${daten.topHobby} (${daten.topMinuten} Min.)`
        : "Noch keine Daten";
}

ladeStatistik();