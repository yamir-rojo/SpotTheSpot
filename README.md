<p align="center">
  <img src="docs/banner.jpg" width="320" alt="SpotTheSpot" />
</p>

<h1 align="center">✦ SpotTheSpot</h1>

<p align="center">
  <b>Un solo <code>.exe</code> que parchea Spotify con SpotX y le pone la skin SpotTheSpot.</b><br/>
  Lo abres, eliges una opción y queda todo listo. 🎧
</p>

<p align="center">
  <a href="../../releases/latest"><img alt="Descargar" src="https://img.shields.io/badge/⬇️_Descargar-SpotTheSpot.exe-2759f5?style=for-the-badge"></a>
</p>

<p align="center">
  <img alt="Windows" src="https://img.shields.io/badge/Windows-7%20→%2011-0078D6?logo=windows&logoColor=white">
  <img alt="Portable" src="https://img.shields.io/badge/portable-sin%20instalador-success">
  <img alt="SpotX" src="https://img.shields.io/badge/powered%20by-SpotX-1DB954">
  <img alt="Spicetify" src="https://img.shields.io/badge/skin%20con-Spicetify-9db2e4">
</p>

---

## 🚀 Cómo se usa

1. ⬇️ Descarga **`SpotTheSpot.exe`** desde [Releases](../../releases/latest).
2. ▶️ Ábrelo (puede ir en cualquier carpeta, no necesita instalación).
3. 🔢 Pulsa **Enter** para la opción recomendada, o elige otra:

| Opción | Qué hace |
|:--:|---|
| **1** | ⚡ Instalación automática de SpotX **+ skin SpotTheSpot** (recomendada) |
| **2** | 🆕 SpotX con tema nuevo (pide confirmaciones) **+ skin** |
| **3** | 🕰️ SpotX con tema antiguo (v1.2.13), sin skin |
| **4** | 💎 SpotX para cuenta Premium **+ skin** |
| **5** | 🎨 Solo aplicar o reaplicar la skin |
| **6** | 🧹 Desinstalar todo (parche y skin) |

> 💡 También acepta parámetros: `SpotTheSpot.exe --skin-only`, `--no-skin`, `--uninstall`, o cualquier parámetro de SpotX (por ejemplo `-new_theme -no_pause`).

Si Spotify no está instalado, SpotX lo descarga e instala. Si quedó una skin anterior o el cliente en un estado a medias, el programa lo repara solo antes de continuar.

---

## 🟢 Qué hace SpotX

[SpotX](https://github.com/SpotX-Official/SpotX) es un parche para el cliente de escritorio de Spotify en Windows:

- 🚫 **Bloquea los anuncios** de banner, vídeo y audio del cliente.
- 🎙️ **Oculta pódcast, episodios y audiolibros** de la página principal (opcional).
- 🔒 **Bloquea las actualizaciones automáticas** de Spotify (opcional).
- 🧪 Activa algunas **funciones experimentales** nativas.
- 📵 **Desactiva el envío de analíticas**.
- ⚙️ Admite [parámetros avanzados de instalación](https://github.com/SpotX-Official/SpotX/discussions/60).

El `.exe` descarga siempre la última versión del script de SpotX; si no hay conexión, usa la copia que lleva incrustada.

---

## ✦ Qué hace la skin SpotTheSpot

Una skin retro en azul para Spotify, aplicada con [Spicetify](https://github.com/spicetify/cli):

- 🎨 **Tema azul retro**: paleta oscura azul marino con acentos azules y tipografía monoespaciada.
- 🖼️ **Fondo con la portada difuminada** de la canción que suena, con más color y brillo.
- 🎧 **Reproductor a la izquierda**: portada grande, título, artista, controles, barra de progreso y volumen.
- ✦ **Página SpotTheSpot**: tu biblioteca en una cuadrícula de portadas (incluye mosaicos de playlists y «Canciones que te gustan»).
- 🪟 **Paneles transparentes** que se mezclan con el fondo, sin recuadros de colores en las páginas de playlist y artista.
- 📌 **Barras fijas alineadas** al desplazarte por una lista, con un desenfoque suave para que los textos no se solapen.
- 🔐 **Acento azul** también en la pantalla de inicio de sesión.

---

## 🛠️ Compilar desde el código

No hace falta instalar nada: usa el compilador de C# que ya trae Windows.

```powershell
git clone https://github.com/yamir-rojo/SpotTheSpot.git
cd SpotTheSpot
.\build.ps1
```

El resultado queda en `dist\SpotTheSpot.exe`.

```text
src/                   Launcher.cs (menú, reparación del cliente, aplicación de la skin)
assets/Skin/           Tema (user.css, color.ini) y app personalizada SpotTheSpot
assets/Spicetify/      Binario de Spicetify que se incrusta
res/icon.ico           Icono del .exe
third_party/SpotX/     Script de SpotX (copia offline) y su licencia
third_party/Spicetify/ Licencia de Spicetify
build.ps1              Script de compilación
```

---

## 🙏 Créditos

- 💚 **[SpotX](https://github.com/SpotX-Official/SpotX)** por [amd64fox](https://github.com/amd64fox) y la comunidad de SpotX. Todo el parcheo de Spotify es trabajo suyo. Licencia MIT.
- 🌶️ **[Spicetify](https://github.com/spicetify/cli)** por [khanhas](https://github.com/khanhas) y colaboradores, el motor que aplica la skin. Licencia LGPL-2.1.
- ✦ **SpotTheSpot**: la skin y este lanzador portable.

## ⚠️ Aviso

Proyecto no oficial, sin relación con Spotify AB. Modificar el cliente de Spotify puede ir en contra de sus términos de servicio; úsalo bajo tu propia responsabilidad. El software se ofrece «tal cual», sin garantías.

## 📄 Licencia

El lanzador y la skin están bajo licencia [MIT](LICENSE). SpotX y Spicetify conservan sus propias licencias (ver `third_party/`).

