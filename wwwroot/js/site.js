// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Elementos do DOM
document.addEventListener('DOMContentLoaded', function() {
    // Inicializar tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    const tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
    
    // Verificar modo escuro salvo
    checkSavedTheme();
    
    // Configurar evento para toggle de tema
    setupThemeToggle();
    
    // Destacar link ativo na navbar
    highlightActiveNavLink();
    
    // Animar elementos ao carregar
    animateElementsOnLoad();
    
    // Configurar feedback visual nos formulários
    setupFormValidationFeedback();
    
    // Adicionar efeitos de hover em cartões
    setupCardHoverEffects();
    
    // Inicializar animação das barras de progresso
    animateProgressBars();
    
    // Configurar animação de status badges
    setupStatusBadges();
});

// Verificar e aplicar tema salvo
function checkSavedTheme() {
    const savedTheme = localStorage.getItem('theme');
    
    if (savedTheme === 'dark') {
        document.body.classList.add('dark-theme');
        updateThemeIcon(true);
    }
}

// Configurar toggle de tema claro/escuro
function setupThemeToggle() {
    const themeToggle = document.getElementById('themeToggle');
    if (!themeToggle) return;
    
    themeToggle.addEventListener('click', function() {
        document.body.classList.toggle('dark-theme');
        const isDarkMode = document.body.classList.contains('dark-theme');
        
        // Salvar preferência
        localStorage.setItem('theme', isDarkMode ? 'dark' : 'light');
        
        // Atualizar ícone
        updateThemeIcon(isDarkMode);
    });
}

// Atualizar ícone de tema
function updateThemeIcon(isDarkMode) {
    const themeToggle = document.getElementById('themeToggle');
    if (!themeToggle) return;
    
    const icon = themeToggle.querySelector('i');
    if (!icon) return;
    
    if (isDarkMode) {
        icon.classList.replace('fa-moon', 'fa-sun');
    } else {
        icon.classList.replace('fa-sun', 'fa-moon');
    }
}

// Destacar link ativo na navbar
function highlightActiveNavLink() {
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
    
    navLinks.forEach(link => {
        const linkPath = link.getAttribute('href');
        if (linkPath && currentPath.includes(linkPath) && linkPath !== '/') {
            link.classList.add('active');
        } else if (linkPath === '/' && currentPath === '/') {
            link.classList.add('active');
        }
    });
}

// Animar elementos na carga da página
function animateElementsOnLoad() {
    // Animar cartões com atraso sequencial
    const cards = document.querySelectorAll('.card');
    cards.forEach((card, index) => {
        if (!card.classList.contains('animate__animated')) {
            card.classList.add('animate__animated', 'animate__fadeIn');
            card.style.animationDelay = `${index * 0.1}s`;
        }
    });
}

// Configurar feedback visual em formulários
function setupFormValidationFeedback() {
    const forms = document.querySelectorAll('.needs-validation');
    
    forms.forEach(form => {
        form.addEventListener('submit', function(event) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
            }
            
            form.classList.add('was-validated');
        }, false);
    });
}

// Adicionar efeitos de hover em cartões
function setupCardHoverEffects() {
    const cards = document.querySelectorAll('.card');
    
    cards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-5px)';
            this.style.boxShadow = '0 8px 15px rgba(0, 0, 0, 0.1)';
            this.style.transition = 'all 0.3s ease';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0)';
            this.style.boxShadow = '0 4px 6px rgba(0, 0, 0, 0.1)';
        });
    });
}

// Animar barras de progresso
function animateProgressBars() {
    const progressBars = document.querySelectorAll('.progress-bar');
    
    progressBars.forEach(bar => {
        const value = bar.getAttribute('aria-valuenow');
        
        // Iniciar com largura 0 e animar para o valor real
        bar.style.width = '0%';
        
        setTimeout(() => {
            bar.style.width = value + '%';
            bar.style.transition = 'width 1s ease-in-out';
        }, 300);
    });
}

// Configurar animações para status badges
function setupStatusBadges() {
    const statusBadges = document.querySelectorAll('.status-badge');
    
    statusBadges.forEach(badge => {
        badge.addEventListener('mouseenter', function() {
            this.classList.add('animate__animated', 'animate__pulse');
        });
        
        badge.addEventListener('mouseleave', function() {
            this.classList.remove('animate__animated', 'animate__pulse');
        });
    });
}

// Função para mostrar mensagens de alerta
function showAlert(message, type = 'success') {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show animate__animated animate__fadeIn`;
    alertDiv.innerHTML = `
        <i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-circle'} me-2"></i>
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    `;
    
    // Inserir alerta no início do container principal
    const container = document.querySelector('.container');
    if (container) {
        container.insertBefore(alertDiv, container.firstChild);
        
        // Auto-fechar após 5 segundos
        setTimeout(() => {
            alertDiv.classList.replace('animate__fadeIn', 'animate__fadeOut');
            setTimeout(() => {
                alertDiv.remove();
            }, 1000);
        }, 5000);
    }
}

// Função para confirmar exclusão
function confirmDelete(event, itemName) {
    if (!confirm(`Tem certeza que deseja excluir ${itemName}? Esta ação não pode ser desfeita.`)) {
        event.preventDefault();
        return false;
    }
    return true;
}
