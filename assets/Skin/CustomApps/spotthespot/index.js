function render() {
  const { React } = Spicetify;
  return React.createElement(SpotTheSpotLibrary);
}

function SpotTheSpotLibrary() {
  const { React, Platform } = Spicetify;
  const h = React.createElement;
  const [lists, setLists] = React.useState(null);
  const [error, setError] = React.useState(false);
  const t = (es, en) => navigator.language.toLowerCase().startsWith("es") ? es : en;

  React.useEffect(() => {
    let mounted = true;
    async function load() {
      try {
        const result = await Platform.RootlistAPI.getContents({ flatten: true });
        const rows = result.items ?? result.rows ?? [];
        if (mounted) setLists(rows.filter(row => /^spotify:playlist:[a-z0-9]{22}$/i.test(row?.uri ?? "")));
      } catch {
        if (mounted) setError(true);
      }
    }
    load();
    return () => { mounted = false; };
  }, [Platform]);

  function cover(url, glyph) {
    const asUrl = id => "https://i.scdn.co/image/" + id;
    if (typeof url === "string" && url.startsWith("spotify:mosaic:")) {
      // Las playlists sin portada propia traen un mosaico de 4 carátulas: se dibuja en cuadrícula 2x2.
      const ids = url.split(":").slice(2).filter(id => /^[a-z0-9]+$/i.test(id));
      if (ids.length >= 4) {
        return h("div", { className: "sts-mosaic" },
          ids.slice(0, 4).map((id, i) => h("img", { key: i, src: asUrl(id), alt: "", loading: "lazy" })));
      }
      if (ids.length) return h("img", { src: asUrl(ids[0]), alt: "", loading: "lazy" });
    }
    const image = typeof url === "string" && /^(?:https:\/\/|spotify:image:)/.test(url)
      ? url.replace(/^spotify:image:/, "https://i.scdn.co/image/") : "";
    return image ? h("img", { src: image, alt: "", loading: "lazy" })
      : h("span", { className: "sts-placeholder", "aria-hidden": true }, glyph || "✦");
  }

  function card(title, url, href, key, glyph) {
    return h("button", { type: "button", key, className: "sts-card", title, onClick: () => Platform.History.push(href) },
      h("div", { className: "sts-thumb" },
        cover(url, glyph),
        h("span", { className: "sts-card-arrow", "aria-hidden": true }, "→")),
      h("span", { className: "sts-card-title" }, title));
  }

  return h("section", { className: "sts-library", "aria-label": t("Tus playlists", "Your playlists") },
    error ? h("p", { className: "sts-notice", role: "status" }, t("No se pudieron cargar tus playlists.", "Your playlists couldn't load.")) : null,
    !error && !lists ? h("p", { className: "sts-notice", role: "status" }, t("Cargando tu biblioteca…", "Loading your library…")) : null,
    h("div", { className: "sts-cards" },
      card(t("Canciones que te gustan", "Liked Songs"), "", "/collection/tracks", "liked", "♥"),
      ...(lists ?? []).map(list => card(list.name ?? list.title ?? "Spotify",
        list.images?.[0]?.url ?? list.images?.[0]?.uri, "/playlist/" + list.uri.split(":").pop(), list.uri))));
}
