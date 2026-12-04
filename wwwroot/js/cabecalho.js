document.addEventListener("DOMContentLoaded", () => {
    // --- 1. LÓGICA DA BUSCA EXPANSÍVEL ---
    const buscaContainer = document.getElementById("busca");
    const botaoBusca = document.getElementById("botao-busca");
    const buscaInput = document.getElementById("busca-input");

    if (botaoBusca && buscaContainer && buscaInput) {
        botaoBusca.addEventListener("click", (e) => {
            const estaAberta = buscaContainer.classList.contains("aberta");

            if (!estaAberta) {
                e.preventDefault(); // Não envia o form ao abrir
                buscaContainer.classList.add("aberta");
                botaoBusca.setAttribute("aria-expanded", "true");
                buscaInput.focus();
            } else if (buscaInput.value.trim() !== "") {
                // Se já está aberta e tem texto digitado, envia a pesquisa!
                buscaContainer.submit();
            } else {
                // Se está aberta e vazia, fecha
                buscaContainer.classList.remove("aberta");
                botaoBusca.setAttribute("aria-expanded", "false");
            }
        });
    }

    // --- 2. LÓGICA DO POP-UP DE PERFIL ---
    const botaoPerfil = document.getElementById("botao-perfil");
    const menuPerfil = document.getElementById("menu-perfil");

    if (botaoPerfil && menuPerfil) {
        botaoPerfil.addEventListener("click", (e) => {
            e.stopPropagation();
            const estaAberto = menuPerfil.classList.contains("aberto");

            if (!estaAberto) {
                menuPerfil.hidden = false;
                // Pequeno delay para o navegador processar o display antes da transição de opacidade
                requestAnimationFrame(() => {
                    menuPerfil.classList.add("aberto");
                });
                botaoPerfil.setAttribute("aria-expanded", "true");
            } else {
                fecharMenuPerfil();
            }
        });

        // Fecha ao clicar fora do menu
        document.addEventListener("click", (e) => {
            if (!menuPerfil.contains(e.target) && !botaoPerfil.contains(e.target)) {
                if (menuPerfil.classList.contains("aberto")) {
                    fecharMenuPerfil();
                }
            }
        });
    }

    function fecharMenuPerfil() {
        menuPerfil.classList.remove("aberto");
        botaoPerfil.setAttribute("aria-expanded", "false");
        // Espera a animação de 0.2s do CSS terminar para aplicar o hidden
        setTimeout(() => {
            if (!menuPerfil.classList.contains("aberto")) {
                menuPerfil.hidden = true;
            }
        }, 200);
    }
});