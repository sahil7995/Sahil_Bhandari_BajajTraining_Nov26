// Add sequential JPEGs to assets/classic-frames/ and assets/ev-frames/.
// Name them ezgif-frame-001.jpg through ezgif-frame-030.jpg; change FRAME_COUNT to match a different sequence length.
const FRAME_COUNT = 30;
const SEQUENCES = [
  { selector: '[data-sequence="classic"]', folder: 'assets/classic-frames' },
  { selector: '[data-sequence="ev"]', folder: 'assets/ev-frames' }
];

const clamp = (value, min, max) => Math.min(max, Math.max(min, value));

function getScrollProgress(element) {
  const start = window.scrollY + element.getBoundingClientRect().top;
  const scrollDistance = Math.max(1, element.offsetHeight - window.innerHeight);
  return clamp((window.scrollY - start) / scrollDistance, 0, 1);
}

function fitImage(context, image, width, height) {
  const scale = Math.max(width / image.naturalWidth, height / image.naturalHeight);
  const drawWidth = image.naturalWidth * scale;
  const drawHeight = image.naturalHeight * scale;
  context.drawImage(image, (width - drawWidth) / 2, (height - drawHeight) / 2, drawWidth, drawHeight);
}

function drawFallback(context, width, height, folder, progress) {
  const background = context.createLinearGradient(0, 0, width, height);
  background.addColorStop(0, '#242820');
  background.addColorStop(0.55, '#34392c');
  background.addColorStop(1, '#171a17');
  context.fillStyle = background;
  context.fillRect(0, 0, width, height);

  context.strokeStyle = 'rgba(200, 217, 106, 0.24)';
  context.lineWidth = 1;
  const centerX = width * 0.69;
  const centerY = height * 0.52;
  const radius = Math.min(width, height) * 0.27;
  for (let ring = 0; ring < 4; ring += 1) {
    context.beginPath();
    context.arc(centerX, centerY, radius * (0.48 + ring * 0.22), 0, Math.PI * 2);
    context.stroke();
  }
  context.beginPath();
  context.moveTo(centerX - radius * 1.5, centerY);
  context.lineTo(centerX + radius * 1.5, centerY);
  context.moveTo(centerX, centerY - radius * 1.5);
  context.lineTo(centerX, centerY + radius * 1.5);
  context.stroke();

  const fontSize = Math.max(11, Math.min(15, width * 0.012));
  context.fillStyle = 'rgba(238, 238, 231, 0.82)';
  context.font = `500 ${fontSize}px 'DM Mono', monospace`;
  context.fillText('SEQUENCE FRAMES NOT FOUND', width * 0.08, height * 0.83);
  context.fillStyle = 'rgba(200, 217, 106, 0.9)';
  context.font = `${Math.max(10, fontSize - 2)}px 'DM Mono', monospace`;
  context.fillText(`${folder}/ezgif-frame-001.jpg — ezgif-frame-030.jpg`, width * 0.08, height * 0.83 + fontSize * 1.8);
  context.fillStyle = 'rgba(238, 238, 231, 0.44)';
  context.fillText(`SCROLL POSITION  ${String(Math.round(progress * 100)).padStart(2, '0')}%`, width * 0.08, height * 0.83 + fontSize * 3.5);
}

function setupSequence(stage, folder) {
  const canvas = stage.querySelector('canvas');
  const context = canvas.getContext('2d');
  const progressBar = stage.querySelector('.sequence-progress span');
  const cues = [...stage.querySelectorAll('.sequence-cue')];
  const frames = Array.from({ length: FRAME_COUNT }, (_, index) => {
    const image = new Image();
    const filename = `ezgif-frame-${String(index + 1).padStart(3, '0')}.jpg`;
    image.src = `${folder}/${filename}`;
    image.onload = draw;
    image.onerror = draw;
    return image;
  });
  let progress = 0;
  let width = 0;
  let height = 0;
  let pixelRatio = 1;

  function resize() {
    pixelRatio = Math.min(window.devicePixelRatio || 1, 2);
    width = canvas.clientWidth;
    height = canvas.clientHeight;
    canvas.width = Math.round(width * pixelRatio);
    canvas.height = Math.round(height * pixelRatio);
    context.setTransform(pixelRatio, 0, 0, pixelRatio, 0, 0);
    draw();
  }

  function draw() {
    if (!width || !height) return;
    const frameIndex = Math.round(progress * (FRAME_COUNT - 1));
    const selectedFrame = frames[frameIndex];
    if (selectedFrame?.complete && selectedFrame.naturalWidth > 0) {
      fitImage(context, selectedFrame, width, height);
    } else {
      const nearestLoaded = frames
        .map((image, index) => ({ image, distance: Math.abs(index - frameIndex) }))
        .filter(({ image }) => image.complete && image.naturalWidth > 0)
        .sort((first, second) => first.distance - second.distance)[0]?.image;
      if (nearestLoaded) fitImage(context, nearestLoaded, width, height);
      else drawFallback(context, width, height, folder, progress);
    }
  }

  function update() {
    progress = getScrollProgress(stage);
    progressBar.style.width = `${progress * 100}%`;
    cues.forEach((cue) => {
      const start = Number(cue.dataset.start);
      const end = Number(cue.dataset.end);
      const fade = 0.035;
      const opacity = Math.min(
        clamp((progress - start) / fade, 0, 1),
        clamp((end - progress) / fade, 0, 1)
      );
      cue.style.opacity = String(opacity);
      cue.classList.toggle('is-active', opacity > 0.5);
      cue.setAttribute('aria-hidden', String(opacity < 0.5));
    });
    draw();
  }

  resize();
  update();
  return { resize, update };
}

const sequences = SEQUENCES
  .map(({ selector, folder }) => {
    const stage = document.querySelector(selector);
    return stage ? setupSequence(stage, folder) : null;
  })
  .filter(Boolean);

let scheduled = false;
function scheduleUpdate() {
  if (scheduled) return;
  scheduled = true;
  window.requestAnimationFrame(() => {
    sequences.forEach(({ update }) => update());
    scheduled = false;
  });
}

window.addEventListener('scroll', scheduleUpdate, { passive: true });
window.addEventListener('resize', () => {
  sequences.forEach(({ resize }) => resize());
  scheduleUpdate();
}, { passive: true });