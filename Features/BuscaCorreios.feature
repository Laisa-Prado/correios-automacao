# language: pt
Funcionalidade: Busca de CEP e rastreamento nos Correios
  Como cliente dos Correios
  Quero consultar CEPs e encomendas
  Para confirmar endereços e entregas

  Cenário: Consultar CEP inexistente, CEP válido e código de rastreamento incorreto
    Dado que estou na tela inicial dos Correios
    Quando procuro pelo CEP "80700000"
    Então o CEP não deve existir
    Quando volto para a tela inicial
    E procuro pelo CEP "01013-001"
    Então o endereço deve ser "Rua Quinze de Novembro" em "São Paulo/SP"
    Quando volto para a tela inicial
    E procuro o código de rastreamento "SS987654321BR"
    Então o código não deve estar correto
