base.apk (111 MB) excede el límite de 100 MB por archivo de GitHub, así que va partido:
  cat base.apk.part00.part base.apk.part01.part > base.apk
  sha256sum -c sha256sums.txt   (desde esta carpeta, tras reconstruir)
El juego original es un XAPK: instalar base.apk + config.arm64_v8a.apk juntos (ej. con adb install-multiple o SAI).
