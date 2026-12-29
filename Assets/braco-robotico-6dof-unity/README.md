# Braço robótico 6 DOF — modelo 3D para Unity

Modelo CAD da mesma família do kit comprado no Mercado Livre
(anúncio MLB-5396998825, "braço robótico de garra de metal 6 DOF com kit mecânico"):
suportes de alumínio, garra metálica e servos MG996R.

## Fonte

- Tutorial e arquivos originais: Automatic Addison,
  "How to Build a DIY Aluminium 6-DOF Robotic Arm From Scratch"
  https://automaticaddison.com/how-to-build-a-diy-aluminium-6-dof-robotic-arm-from-scratch/
- Pasta pública com os STLs:
  https://drive.google.com/drive/folders/1qxG93VuVd_5UFDO-JclJPosKGj1U45Qc?usp=sharing
- Baixado e convertido em 2026-12-28. Uso pessoal/estudo; confira os termos do autor
  antes de redistribuir ou usar comercialmente.

## Conteúdo

- `unity-obj/` — peças convertidas para OBJ, formato que a Unity importa direto.
  - `robotic_arm_6dof.obj` — braço montado inteiro, numa pose só (malha única,
    não articula; serve de referência visual e de medidas).
  - As demais são as peças separadas: suportes (multifuncional, longo em U, em L),
    garra (palma, dedos, elos), servo MG996R, horn de alumínio, rolamento,
    parafusos M3, porca e espaçadores.
  - `_medidas.json` — tamanho de cada peça em cm e limites (bounding box) em metros.
- `originais-stl/` — STLs originais baixados, sem alteração (milímetros, Z para cima).

## Conversão feita

1. Escala: milímetros → metros (a Unity trabalha em metros; 1 unidade = 1 m).
   O braço montado mede cerca de 33,3 × 9,0 × 28,4 cm na pose do modelo.
2. Eixos: o CAD usa Z para cima; o OBJ foi girado para Y para cima, que é o
   padrão da Unity. Ao importar, a peça já entra "em pé", sem precisar girar -90° em X.
3. A origem (pivô) de cada peça foi mantida como veio do CAD. Isso significa que
   o pivô nem sempre cai exatamente no eixo do servo: ao montar a hierarquia de
   juntas, provavelmente você vai querer um GameObject vazio por junta, posicionado
   no eixo de rotação, com a peça como filha deslocada até encaixar.

## Como usar na Unity

1. Arraste a pasta `unity-obj/` para dentro de `Assets/` do projeto.
2. Para o gêmeo articulado, monte a hierarquia junta a junta
   (base → ombro → cotovelo → punho → garra), reutilizando as peças repetidas
   (o kit real usa vários suportes iguais e 6 servos MG996R).
3. Use `robotic_arm_6dof.obj` ao lado como referência de como as peças se encaixam.

## Ressalva

Existem variantes desse kit (base em disco, contagem de suportes um pouco
diferente). A estrutura de juntas é a mesma, mas trate as proporções como
provisórias até o kit chegar e comparar peça por peça com o real.
