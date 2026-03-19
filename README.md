# 🧮 Calculadora - C# com Interface Web

Uma calculadora web moderna e responsiva desenvolvida com **HTML5**, **CSS3**, **JavaScript** e **C#**, com interface intuitiva de botões estilizados.

---

## 📋 Sumário

- [Características](#características)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Como Funciona](#como-funciona)
- [Como Testar](#como-testar)
- [Requisitos](#requisitos)
- [Instalação](#instalação)
- [Uso](#uso)

---

## ✨ Características

### Interface
- ✅ Botões numerados de **0 a 9**
- ✅ Operações matemáticas: **Adição (+)**, **Subtração (−)**, **Multiplicação (×)**, **Divisão (÷)**
- ✅ Design **responsivo** para dispositivos móveis e desktop
- ✅ **Gradientes coloridos** e animações suaves
- ✅ Display grande para fácil visibilidade
- ✅ Suporte a **teclado** do computador

### Funcionalidades
- ✅ Cálculos em tempo real
- ✅ Botão **Limpar (C)** - reseta tudo
- ✅ Botão **Deletar (←)** - remove o último dígito
- ✅ Botão **Percentual (%)** - converte para porcentagem
- ✅ Ponto decimal (**.**) - suporta números decimais
- ✅ Proteção contra **divisão por zero**
- ✅ Limite de casas decimais para evitar erros de arredondamento
- ✅ Notação científica para números muito grandes

---

## 📁 Estrutura do Projeto

```
Calculadora-C-/
├── index.html          # Interface HTML
├── style.css           # Estilos e design responsivo
├── script.js           # Lógica da calculadora em JavaScript
├── Calculator.cs       # Backend/Lógica em C# (opcional)
└── README.md          # Este arquivo
```

### Descrição dos Arquivos

| Arquivo | Descrição |
|---------|-----------|
| **index.html** | Estrutura HTML com botões, display e links |
| **style.css** | Estilos visuais, gradientes, animações e responsividade |
| **script.js** | Classe Calculator com lógica de operações e eventos |
| **Calculator.cs** | Implementação em C# para backend (não carregado no frontend) |

---

## 🔧 Como Funciona

### Fluxo de Operação

```
1. Usuário clica em um número (0-9)
   ↓
2. Display atualiza mostrando o número
   ↓
3. Usuário clica em um operador (+, −, ×, ÷)
   ↓
4. Valor é armazenado em 'previousValue'
   ↓
5. Usuário digita outro número
   ↓
6. Usuário clica em "=" ou outro operador
   ↓
7. Cálculo é executado e resultado aparece no display
   ↓
8. Próxima operação começa
```

### Componentes Principais

#### **HTML (index.html)**
- Grid de 4 colunas para os botões
- Display com input readonly
- Seção de controles (C, ←, %)
- Footer com links

#### **CSS (style.css)**
- Gradientes coloridos para diferentes tipos de botões
- Flexbox e Grid para layout responsivo
- Animações de hover e transições
- Media queries para mobile (<480px) e muito pequeno (<320px)

#### **JavaScript (script.js)**
- Classe `Calculator` gerencia todo o estado
- Método `calculate()` realiza operações matemáticas
- Listeners para cliques de botão
- Suporte a teclado (Enter, Backspace, Escape, etc.)

#### **C# (Calculator.cs)**
- Classe com métodos puros para operações
- Classe `CalculationHistory` para rastrear operações
- Validações de erro (divisão por zero)
- Arredondamento seguro de decimais

---

## 🧪 Como Testar

### Método 1: Abrir Diretamente no Navegador

1. **Localize o arquivo**:
   ```
   c:\Users\nicol\Downloads\aforamentos-florianopolis-main\aforamentos-florianopolis-main\Calculadora-C-\index.html
   ```

2. **Duplo clique** no arquivo `index.html` ou arraste para o navegador

3. **A calculadora abrirá** no seu navegador padrão

### Método 2: Usar um Servidor Local (Recomendado)

#### Com Python 3:
```bash
cd Calculadora-C-
python -m http.server 8000
```
Depois acesse: `http://localhost:8000`

#### Com Node.js (http-server):
```bash
cd Calculadora-C-
npx http-server
```

#### Com Live Server (VS Code):
1. Instale a extensão "Live Server" no VS Code
2. Clique direito em `index.html`
3. Selecione "Open with Live Server"

---

## ✅ Testes Implementados

### Teste 1: Adição
```
Entrada: 5 + 3 =
Esperado: 8
```

### Teste 2: Subtração
```
Entrada: 10 − 4 =
Esperado: 6
```

### Teste 3: Multiplicação
```
Entrada: 6 × 7 =
Esperado: 42
```

### Teste 4: Divisão
```
Entrada: 20 ÷ 4 =
Esperado: 5
```

### Teste 5: Operações em Sequência
```
Entrada: 2 + 3 + 5 =
Esperado: 10
```

### Teste 6: Decimal
```
Entrada: 5.5 + 2.3 =
Esperado: 7.8
```

### Teste 7: Percentual
```
Entrada: 100, clica %, resultado =
Esperado: 1
```

### Teste 8: Divisão por Zero
```
Entrada: 5 ÷ 0 =
Esperado: Alerta de erro - "Divisão por zero não permitida!"
```

### Teste 9: Deletar Digit
```
Entrada: 123, clica ←
Esperado: 12
```

### Teste 10: Limpar Tudo
```
Entrada: Qualquer número, clica C
Esperado: Display volta a "0"
```

---

## 🎮 Como Usar

### Com Mouse/Toque

| Botão | Função |
|-------|--------|
| **0-9** | Insere números |
| **+, −, ×, ÷** | Define operação matemática |
| **=** | Realiza o cálculo |
| **C** | Limpa e reseta tudo |
| **←** | Remove o último dígito |
| **%** | Converte em porcentagem |
| **.** | Adiciona ponto decimal |

### Com Teclado

| Tecla | Função |
|-------|--------|
| **0-9** | Insere números |
| **+, −** | Operadores +/− |
| **\*** | Multiplicação |
| **/** | Divisão |
| **Enter ou =** | Igual |
| **Backspace** | Deletar último dígito |
| **Escape** | Limpar (C) |
| **%** | Percentual |

---

## 📋 Requisitos

- ✅ Navegador moderno (Chrome, Firefox, Safari, Edge)
- ✅ Conexão com internet (não obrigatória - funciona offline)
- ✅ Nenhuma instalação necessária

### Para usar o C# (Backend):
- .NET Framework ou .NET Core
- Visual Studio ou VS Code com extensão C#

---

## 🚀 Instalação

### Passo 1: Clone ou Baixe o Projeto
```bash
git clone https://github.com/seu-usuario/calculadora-csharp.git
cd Calculadora-C-
```

### Passo 2: Abra no Navegador
Simplesmente abra o arquivo `index.html` em qualquer navegador.

### Passo 3 (Opcional): Compile o C# em Visual Studio
```bash
csc Calculator.cs -out:Calculator.exe
```

---

## 🎨 Personalização

### Mudar Cores
Edite o arquivo `style.css` e altere os valores de `linear-gradient`:

```css
.btn-number {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}
```

### Adicionar Mais Funcionalidades
Edite o arquivo `script.js` e adicione novos handlers:

```javascript
// Exemplo: Adicionar raiz quadrada
document.getElementById('sqrt').addEventListener('click', () => {
    this.currentValue = Math.sqrt(this.currentValue);
    this.updateDisplay();
});
```

---

## 🐛 Solução de Problemas

### A calculadora não aparece
- ✅ Certifique-se de que todos os 3 arquivos estão no mesmo diretório
- ✅ Verifique se os nomes dos arquivos estão corretos (case-sensitive no Linux)

### Os estilos não carregam
- ✅ Recarregue a página (Ctrl+R ou Cmd+R)
- ✅ Limpe o cache (Ctrl+Shift+Delete)

### Os botões não funcionam
- ✅ Verifique o console do navegador (F12) para erros
- ✅ Certifique-se de que o JavaScript está habilitado

---

## 📝 Licença

Este projeto é **livre para uso e modificação**. Sinta-se à vontade para adaptá-lo conforme necessário!

---

## 👨‍💻 Autor

Desenvolvido como uma calculadora web moderna com suporte a C#.

---

## 📞 Links Úteis

- [Documentação HTML](https://developer.mozilla.org/pt-BR/docs/Web/HTML)
- [Documentação CSS](https://developer.mozilla.org/pt-BR/docs/Web/CSS)
- [Documentação JavaScript](https://developer.mozilla.org/pt-BR/docs/Web/JavaScript)
- [Documentação C#](https://docs.microsoft.com/pt-br/dotnet/csharp/)

---

**Última atualização**: 19 de março de 2026#   C a l c u l a r - e m - C -  
 