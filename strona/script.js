// Pokaz na zrzutach z gry: suwak wybiera jedną z trzech wersji tej samej kwestii
// (0: po polsku, 1: po polsku z oryginalnymi nazwami, 2: oryginał).
const $ = id => document.getElementById(id);
const mode = $("mode");
const stops = document.querySelectorAll(".stops button");

function render() {
  $("screen").dataset.state = mode.value;
  stops.forEach(b => b.setAttribute("aria-pressed", String(b.dataset.stop === mode.value)));
}
mode.addEventListener("input", render);
stops.forEach(b => b.addEventListener("click", () => { mode.value = b.dataset.stop; render(); }));

const gallery = $("gallery");
const step = dir => gallery.scrollBy({ left: dir * gallery.querySelector("figure").offsetWidth, behavior: "smooth" });
$("prev-shot").addEventListener("click", () => step(-1));
$("next-shot").addEventListener("click", () => step(1));
gallery.addEventListener("keydown", e => {
  if (e.key === "ArrowLeft") { e.preventDefault(); step(-1); }
  if (e.key === "ArrowRight") { e.preventDefault(); step(1); }
});

render();
