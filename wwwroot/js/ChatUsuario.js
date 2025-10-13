const input = document.querySelector("#mensagemInput");
const btn = document.querySelector("#enviarBtn");
const mensagensDiv = document.querySelector("#mensagens");

async function enviarMensagem() {
    const texto = input.value.trim()
    if (!texto) return;

    // Mensagem do usuário
    const userMsg = document.createElement("div");
    userMsg.className = "message user";
    userMsg.textContent = texto;
    mensagensDiv.appendChild(userMsg);

    input.value = "";
    input.disabled = true;
    btn.disabled = true;

    mensagensDiv.scrollTop = mensagensDiv.scrollHeight;

    // Loader da IA
    const loader = document.createElement("div");
    loader.className = "message bot typing";
    loader.textContent = "Digitando...";
    mensagensDiv.appendChild(loader);
    mensagensDiv.scrollTop = mensagensDiv.scrollHeight;

    try {
        const res = await fetch("/Usuario/EnviarMensagem", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(
                {
                    Titulo: texto.substring(0, 20),
                    Descricao: texto
                }
            )
        });

        const data = await res.json();


        // Remove loader
        loader.remove();

        // Resposta da IA
        const iaMsg = document.createElement("div");
        iaMsg.className = "message bot";
        iaMsg.textContent = data.resposta;
        mensagensDiv.appendChild(iaMsg);
        mensagensDiv.scrollTop = mensagensDiv.scrollHeight;

    } catch (err) {
        console.error("Erro:", err);
        loader.textContent = "Erro ao enviar mensagem 😞";
    } finally {
        input.disabled = false;
        btn.disabled = false;
        input.focus();
    }
}

// Enviar por botão
btn.addEventListener("click", enviarMensagem);

// Enviar por Enter
input.addEventListener("keydown", function (e) {
    if (e.key === "Enter") {
        e.preventDefault();
        enviarMensagem();
    }
});
