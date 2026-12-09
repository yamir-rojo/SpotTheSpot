(() => {
  const HOME = "/spotthespot";
  const nativeHomes = ["/", "/home"];
  const svg = {
    star: ["0 0 24 24", "M12 1 14.2 9.8 23 12 14.2 14.2 12 23 9.8 14.2 1 12 9.8 9.8Z", true],
    previous: ["0 0 22 22", "M4 3v17M17 3v17L6 11.5Z", true],
    play: ["0 0 20 20", "M3 1 17 10 3 19Z", true],
    pause: ["0 0 18 20", "M1 0h5v20H1zM12 0h5v20h-5z", true],
    next: ["0 0 22 22", "M17 3v17M4 3v17L15 11.5Z", true],
    volume: ["0 0 24 24", "M3 9h4l5-4v14l-5-4H3zM15.5 9.5a3.5 3.5 0 0 1 0 5M18 6a8 8 0 0 1 0 12", false],
    mute: ["0 0 24 24", "M3 9h4l5-4v14l-5-4H3zM16 9l6 6m0-6-6 6", false],
    search: ["0 0 24 24", "M18 10a8 8 0 1 1-16 0 8 8 0 1 1 16 0zM16 16l6 6", false],
    back: ["0 0 24 24", "M20 12H4m7-7-7 7 7 7", false]
  };

  function element(tag, className, label) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (label) node.textContent = label;
    return node;
  }

  function icon(name) {
    const ns = "http://www.w3.org/2000/svg";
    const [box, path, filled] = svg[name];
    const node = document.createElementNS(ns, "svg");
    node.setAttribute("viewBox", box);
    node.setAttribute("aria-hidden", "true");
    const shape = document.createElementNS(ns, "path");
    shape.setAttribute("d", path);
    shape.setAttribute("fill", filled ? "currentColor" : "none");
    if (!filled || name === "previous" || name === "next") {
      shape.setAttribute("stroke", "currentColor");
      shape.setAttribute("stroke-width", "1.6");
      shape.setAttribute("stroke-linecap", "round");
      shape.setAttribute("stroke-linejoin", "round");
    }
    node.append(shape);
    return node;
  }

  function imageUrl(value) {
    if (typeof value !== "string") return "";
    if (value.startsWith("spotify:image:")) return "https://i.scdn.co/image/" + value.slice(14);
    return value.startsWith("https://") ? value : "";
  }

  function install({ Player, Platform }) {
    const history = Platform.History;
    const t = (es, en) => navigator.language.toLowerCase().startsWith("es") ? es : en;
    const changeLabel = (node, label) => { node.title = label; node.setAttribute("aria-label", label); };
    function button(kind, label, action, className = "") {
      const node = element("button", "sts-button " + className);
      node.type = "button";
      changeLabel(node, label);
      node.append(icon(kind));
      node.addEventListener("click", action);
      return node;
    }

    const ambient = element("div", "sts-ambient");
    ambient.setAttribute("aria-hidden", "true");
    let ambientFront = 0;
    let currentImage = null;
    const layers = [element("img"), element("img")];
    layers.forEach(layer => { layer.alt = ""; ambient.append(layer); });

    const left = element("div", "sts-player");
    left.id = "sts-player";
    left.setAttribute("aria-label", t("Reproductor", "Player"));
    const header = element("header", "sts-brand");
    // La estrella abre el menú de usuario nativo (Cuenta, Perfil, Configuración...) justo debajo de ella.
    let menuSince = 0;
    function openUserMenu() {
      const trigger = document.querySelector('[data-testid="user-widget-link"]');
      if (!trigger) { history.push("/preferences"); return; }
      menuSince = Date.now();
      document.body.classList.add("sts-menu-from-star");
      trigger.click();
      // Si el menú no aparece (p. ej. Spotify aún no estaba listo), se reintenta una vez.
      window.setTimeout(() => {
        if (!document.querySelector('[id^="tippy-"] [role="menu"]')) {
          trigger.focus();
          trigger.click();
        }
      }, 450);
    }
    header.append(button("star", t("Menú de usuario", "User menu"), openUserMenu, "sts-logo"),
      element("span", "", "SpotTheSpot"));

    const player = element("section", "sts-player-content");
    let albumPath = "";
    let artistPath = "";
    const cover = button("star", t("Ir al álbum", "Go to album"), () => history.push(albumPath), "sts-cover");
    const coverImage = element("img");
    coverImage.alt = "";
    const coverLabel = element("span", "sts-cover-label", t("Ir al álbum", "Go to album"));
    coverLabel.setAttribute("aria-hidden", "true");
    cover.append(coverImage, coverLabel);
    const title = element("div", "sts-title");
    const artist = element("button", "sts-artist");
    artist.type = "button";
    artist.addEventListener("click", () => { if (artistPath) history.push(artistPath); });

    const controls = element("div", "sts-transport");
    const play = button("play", t("Reproducir", "Play"), () => Player.togglePlay(), "sts-play");
    const mute = button("volume", t("Silenciar", "Mute"), () => Player.toggleMute());
    controls.append(button("previous", t("Anterior", "Previous"), () => Player.back()), play,
      button("next", t("Siguiente", "Next"), () => Player.next()));

    function range(label, max, step, action) {
      const node = element("input", "sts-range");
      node.type = "range";
      node.min = "0";
      node.max = String(max);
      node.step = String(step);
      node.setAttribute("aria-label", label);
      node.addEventListener("input", () => { setRange(node, +node.value, +node.max); });
      node.addEventListener("change", () => action(+node.value));
      return node;
    }

    function setRange(node, value, max) {
      if (+node.max !== max) node.max = String(max);
      if (+node.value !== value) node.value = String(value);
      node.style.setProperty("--sts-fill", (max > 0 ? value / max * 100 : 0) + "%");
    }

    const elapsed = element("span", "sts-time");
    const remaining = element("span", "sts-time");
    const percent = element("span", "sts-percent");
    const seek = range(t("Progreso", "Progress"), 0, 1000, value => Player.seek(value));
    const volume = range(t("Volumen", "Volume"), 1, 0.01, value => Player.setVolume(value));
    const progressRow = element("div", "sts-slider-row");
    progressRow.append(elapsed, seek, remaining);
    const volumeRow = element("div", "sts-slider-row sts-volume-row");
    volumeRow.append(mute, volume, percent);
    player.append(cover, title, artist, controls, progressRow, volumeRow);
    left.append(header, player);

    // Ya no hay buscador propio (queda el de Spotify arriba): solo la flecha de volver en las páginas interiores.
    const search = element("div", "sts-search");
    const back = button("back", t("Volver", "Back"), () => history.goBack(), "sts-back");
    search.append(back);

    function route(pathname) {
      if (nativeHomes.includes(pathname)) {
        setTimeout(() => {
          if (nativeHomes.includes(history.location.pathname)) history.replace(HOME);
        }, 0);
        return;
      }
      const home = pathname === HOME;
      search.hidden = home;
    }

    function resourcePath(uri, type) {
      if (typeof uri !== "string") return "";
      const match = /^spotify:(album|artist):([a-z0-9]{22})$/i.exec(uri);
      return match?.[1] === type ? "/" + type + "/" + match[2] : "";
    }

    let active;
    let muted;
    function readPlayer(get, fallback) {
      try { return get() ?? fallback; }
      catch { return fallback; }
    }

    function refresh(event) {
      const live = globalThis.Spicetify.Player;
      const state = readPlayer(() => live.data, {});
      const origin = readPlayer(() => live.origin?._state, {});
      const item = state.item ?? state.track ?? event?.data?.item ?? origin.item ?? origin.track;
      const meta = item?.metadata ?? {};
      const nativeTrack = item ? null : document.querySelector(".main-nowPlayingWidget-trackInfo");
      const nativeCover = item ? null : document.querySelector(".main-nowPlayingWidget-coverArt img, img.main-nowPlayingWidget-coverArt");
      const nativeTitle = nativeTrack?.querySelector('a[href^="/track/"], a[href^="/episode/"]');
      const nativeArtist = nativeTrack?.querySelector('a[href^="/artist/"]');
      const image = imageUrl(meta.image_xlarge_url ?? meta.image_url ?? item?.album?.images?.[0]?.url ?? nativeCover?.src);
      albumPath = resourcePath(meta.album_uri ?? item?.album?.uri, "album");
      artistPath = resourcePath(meta.artist_uri ?? item?.artists?.[0]?.uri, "artist");
      cover.disabled = !albumPath;
      artist.disabled = !artistPath;
      const name = meta.title ?? item?.name ?? nativeTitle?.textContent ?? t("Nada sonando", "Nothing playing");
      const by = meta.artist_name ?? item?.artists?.[0]?.name ?? nativeArtist?.textContent ?? "";
      if (title.textContent !== name) title.textContent = name;
      if (artist.textContent !== by) artist.textContent = by;

      if (image !== currentImage) {
        currentImage = image;
        coverImage.hidden = !image;
        if (image) {
          // Spotify suele dar la miniatura de 64 px: pedimos la de 640 px y, si no existe, la original.
          const big = image.replace(/(ab67616d0000)[0-9a-f]{4}/, "$1b273");
          coverImage.onerror = () => { coverImage.onerror = null; coverImage.src = image; };
          coverImage.src = big;
          const outgoing = layers[ambientFront];
          ambientFront = 1 - ambientFront;
          const incoming = layers[ambientFront];
          incoming.onerror = () => { incoming.onerror = null; incoming.src = image; };
          incoming.onload = () => {
            if (currentImage !== image || layers[ambientFront] !== incoming) return;
            incoming.classList.add("is-current");
            outgoing.classList.remove("is-current");
          };
          incoming.src = big;
        } else layers.forEach(layer => layer.classList.remove("is-current"));
      }

      const playing = !!readPlayer(() => Player.isPlaying(), false);
      if (playing !== active) {
        active = playing;
        play.replaceChildren(icon(active ? "pause" : "play"));
        changeLabel(play, active ? t("Pausar", "Pause") : t("Reproducir", "Play"));
      }
      const silent = !!readPlayer(() => Player.getMute(), false);
      if (silent !== muted) {
        muted = silent;
        mute.replaceChildren(icon(silent ? "mute" : "volume"));
        changeLabel(mute, silent ? t("Activar sonido", "Unmute") : t("Silenciar", "Mute"));
      }

      const duration = Math.max(0, readPlayer(() => Player.getDuration(), 0));
      const position = Math.max(0, Math.min(duration, readPlayer(() => Player.getProgress(), 0)));
      const level = silent ? 0 : Math.max(0, Math.min(1, readPlayer(() => Player.getVolume(), 0)));
      elapsed.textContent = readPlayer(() => Player.formatTime(position), "0:00");
      remaining.textContent = readPlayer(() => Player.formatTime(duration), "0:00");
      percent.textContent = String(Math.round(level * 100));
      seek.disabled = duration === 0;
      if (!seek.matches(":active")) setRange(seek, position, duration);
      if (!volume.matches(":active")) setRange(volume, level, 1);
    }

    function mount() {
      const root = document.querySelector(".Root__top-container");
      const sidebar = root?.querySelector(".Root__nav-bar");
      const content = root?.querySelector(".Root__main-view");
      if (!root || !sidebar || !content) return;
      if (ambient.parentElement !== root) root.prepend(ambient);
      if (left.parentElement !== sidebar) sidebar.append(left);
      if (search.parentElement !== content) content.prepend(search);
      if (left.isConnected && search.isConnected) document.body.classList.add("sts-active");
    }

    // Avisos promocionales de Spotify (p. ej. "¿Quieres escuchar música diferente?" del DJ):
    // aparecen sobre el panel izquierdo y no se pueden cerrar, así que se cierran y ocultan solos.
    const closeWords = /^(cerrar|close|dismiss|descartar|fechar|fermer|schlie)/i;
    const promoWords = /\bDJ\b/;
    let promoScan = 0;
    function dismissPromos() {
      promoScan = 0;
      for (const closeButton of document.querySelectorAll("button[aria-label]")) {
        if (!closeWords.test(closeButton.getAttribute("aria-label") || "")) continue;
        if (closeButton.closest(".Root__main-view, #sts-player, .sts-search, [role=dialog], [role=menu], [id^=tippy-], #context-menu")) continue;
        let box = closeButton.parentElement;
        for (let depth = 0; box && depth < 5; depth++, box = box.parentElement) {
          const rect = box.getBoundingClientRect();
          if (rect.width > 520 || rect.height > 320) { box = null; break; }
          if (promoWords.test(box.textContent || "") && rect.width > 150) break;
        }
        if (!box) continue;
        try { closeButton.click(); } catch { }
        box.style.setProperty("display", "none", "important");
      }
    }

    function closeStarMenu() {
      if (!document.body.classList.contains("sts-menu-from-star") || Date.now() - menuSince < 800) return;
      if (!document.querySelector('[id^="tippy-"] [role="menu"]')) document.body.classList.remove("sts-menu-from-star");
    }

    const observer = new MutationObserver(() => {
      if (!left.isConnected || !search.isConnected || !ambient.isConnected) mount();
      if (!promoScan) promoScan = window.setTimeout(dismissPromos, 150);
    });
    observer.observe(document.body, { childList: true, subtree: true });
    mount();
    history.listen(update => route(update?.location?.pathname ?? update?.pathname ?? history.location.pathname));
    if (history.location.pathname !== HOME) setTimeout(() => history.replace(HOME), 0);
    route(HOME);
    ["songchange", "onplaypause", "onprogress"].forEach(event => Player.addEventListener(event, refresh));
    window.setInterval(() => { refresh(); closeStarMenu(); }, 400);
    refresh();
  }

  let remaining = 200;
  function waitForSpotify() {
    const app = globalThis.Spicetify;
    if (document.body && app?.Player?.getDuration && app.Platform?.History?.location) install(app);
    else if (--remaining > 0) setTimeout(waitForSpotify, 100);
  }
  waitForSpotify();
})();

// Oculta la imagen de cabecera (fija en Spotify) al desplazar la pagina, para que no quede detras de la lista.
document.addEventListener("scroll", function (e) {
  var t = e.target;
  if (!t || !t.closest || !t.closest(".Root__main-view")) return;
  document.body.classList.toggle("sts-scrolled", t.scrollTop > 24);
}, true);
if (window.Spicetify && Spicetify.Platform && Spicetify.Platform.History) {
  Spicetify.Platform.History.listen(function () { document.body.classList.remove("sts-scrolled"); });
}
