class Calculator {
    constructor() {
        this.display = document.getElementById('display');
        this.currentValue = '0';
        this.previousValue = '';
        this.operation = null;
        this.shouldResetDisplay = false;
        this.initializeEventListeners();
    }

    initializeEventListeners() {
        // Botões de números
        const numberButtons = document.querySelectorAll('.btn-number');
        numberButtons.forEach(button => {
            button.addEventListener('click', (e) => {
                this.handleNumberClick(e.target.dataset.value);
            });
        });

        // Botões de operadores
        const operatorButtons = document.querySelectorAll('.btn-operator');
        operatorButtons.forEach(button => {
            button.addEventListener('click', (e) => {
                this.handleOperator(e.target.dataset.operator);
            });
        });

        // Botão igual
        document.getElementById('equals').addEventListener('click', () => {
            this.handleEquals();
        });

        // Botão limpar
        document.getElementById('clear').addEventListener('click', () => {
            this.clear();
        });

        // Botão deletar
        document.getElementById('delete').addEventListener('click', () => {
            this.deleteLastDigit();
        });

        // Botão percentual
        document.getElementById('percent').addEventListener('click', () => {
            this.handlePercent();
        });

        // Suporte a teclado
        document.addEventListener('keydown', (e) => {
            this.handleKeyboard(e);
        });
    }

    handleNumberClick(value) {
        if (value === '.') {
            // Evita múltiplos pontos
            if (this.currentValue.includes('.')) {
                return;
            }
        }

        if (this.shouldResetDisplay) {
            this.currentValue = value;
            this.shouldResetDisplay = false;
        } else {
            // Evita múltiplos zeros iniciais
            if (this.currentValue === '0' && value !== '.') {
                this.currentValue = value;
            } else {
                this.currentValue += value;
            }
        }

        this.updateDisplay();
    }

    handleOperator(operator) {
        const currentNum = parseFloat(this.currentValue);

        if (this.previousValue === '') {
            this.previousValue = this.currentValue;
        } else if (!this.shouldResetDisplay) {
            this.previousValue = this.calculate(
                parseFloat(this.previousValue),
                currentNum,
                this.operation
            ).toString();
        }

        this.operation = operator;
        this.shouldResetDisplay = true;
        this.updateDisplay();
    }

    handleEquals() {
        if (this.operation === null || this.previousValue === '') {
            return;
        }

        const result = this.calculate(
            parseFloat(this.previousValue),
            parseFloat(this.currentValue),
            this.operation
        );

        this.currentValue = result.toString();
        this.previousValue = '';
        this.operation = null;
        this.shouldResetDisplay = true;
        this.updateDisplay();
    }

    calculate(prev, current, operation) {
        let result = 0;

        switch (operation) {
            case '+':
                result = prev + current;
                break;
            case '-':
                result = prev - current;
                break;
            case '*':
                result = prev * current;
                break;
            case '/':
                if (current === 0) {
                    alert('Erro: Divisão por zero não permitida!');
                    this.clear();
                    return 0;
                }
                result = prev / current;
                break;
            default:
                result = current;
        }

        // Limita casas decimais
        return Math.round(result * 100000000) / 100000000;
    }

    handlePercent() {
        const currentNum = parseFloat(this.currentValue);
        const percentValue = currentNum / 100;
        this.currentValue = percentValue.toString();
        this.shouldResetDisplay = true;
        this.updateDisplay();
    }

    deleteLastDigit() {
        if (this.shouldResetDisplay) {
            return;
        }

        if (this.currentValue.length === 1) {
            this.currentValue = '0';
        } else {
            this.currentValue = this.currentValue.slice(0, -1);
        }

        this.updateDisplay();
    }

    clear() {
        this.currentValue = '0';
        this.previousValue = '';
        this.operation = null;
        this.shouldResetDisplay = false;
        this.updateDisplay();
    }

    updateDisplay() {
        if (this.currentValue.length > 15) {
            this.display.value = parseFloat(this.currentValue).toExponential(8);
        } else {
            this.display.value = this.currentValue;
        }
    }

    handleKeyboard(e) {
        if (/[0-9.]/.test(e.key)) {
            this.handleNumberClick(e.key);
        } else if (e.key === '+' || e.key === '-') {
            this.handleOperator(e.key);
        } else if (e.key === '*') {
            e.preventDefault();
            this.handleOperator('*');
        } else if (e.key === '/') {
            e.preventDefault();
            this.handleOperator('/');
        } else if (e.key === 'Enter' || e.key === '=') {
            e.preventDefault();
            this.handleEquals();
        } else if (e.key === 'Backspace') {
            e.preventDefault();
            this.deleteLastDigit();
        } else if (e.key === 'Escape') {
            e.preventDefault();
            this.clear();
        } else if (e.key === '%') {
            this.handlePercent();
        }
    }
}

// Inicializar calculadora quando a página carregar
document.addEventListener('DOMContentLoaded', () => {
    new Calculator();
});
