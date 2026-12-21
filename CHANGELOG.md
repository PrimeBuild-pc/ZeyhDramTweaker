# Changelog

## 1.4.0 (fork PrimeBuild, 2026-12-21)
- Tensões dos perfis DDR5 EXPO e XMP 3.0 lidas do byte certo e com a codificação certa (um kit de 1.35 V aparecia como 1.295 V ou 1.34 V).
- DDR5 Manual mostra de onde vêm os valores e só usa o perfil do SPD quando todos os pentes são iguais; perfis incompletos são recusados e o limite de 2DPC vale também para três pentes.
- Histórico do TestMem5 separa testes incompletos, aprovados, com erro e interrompidos.
- Interface também em italiano, russo, chinês simplificado e japonês.

## 1.3.0
- Teste de latência da RAM em ns (blocos aleatórios, como o AIDA64, e o pior caso "aleatório total"), com histórico para comparar antes e depois.
- Página Testes: latência e TestMem5 juntos; o histórico do TM5 também lê os testes de outras pastas do TestMem5.

## 1.2.0
- Layout se ajusta a janelas pequenas e telas largas; avisos numa barra só; estado vazio no modo Manual.
- Imagem exportada com data, processador, placa-mãe e memória.
- Formatação única de tensões e RTT.

## 1.1.0
- Coluna "No PC" em todas as abas (BIOS via AMD AOD, SMU via PawnIO).
- TestMem5 embutido.
- Visual novo.

## 1.0.0
- Primeira versão: calculadora Zen 1 a Zen 5, DDR4 e DDR5, leitura do SPD e dos timings atuais.
