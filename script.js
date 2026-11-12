const revealItems = document.querySelectorAll('.reveal');
const skillCards = document.querySelectorAll('.skill-card');
const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
const ambientEffects = document.getElementById('ambient-effects');
const balloonField = document.getElementById('balloon-field');

function revealVisibleItems() {
  revealItems.forEach((item) => {
    const bounds = item.getBoundingClientRect();
    if (bounds.top < window.innerHeight && bounds.bottom > 0) {
      item.classList.add('visible');
    }
  });
}

skillCards.forEach((card, index) => {
  card.style.setProperty('--reveal-delay', `${index * 75}ms`);
});

if (reducedMotion.matches) {
  revealItems.forEach((item) => item.classList.add('visible'));
} else {
  const revealObserver = new IntersectionObserver(
    (entries, observer) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add('visible');
          observer.unobserve(entry.target);
        }
      });
    },
    { threshold: 0.12, rootMargin: '0px 0px -24px 0px' }
  );

  revealItems.forEach((item) => revealObserver.observe(item));
  revealVisibleItems();
}

const yearNode = document.getElementById('year');
if (yearNode) {
  yearNode.textContent = new Date().getFullYear();
}

if (ambientEffects && !reducedMotion.matches) {
  const bubbleCount = 8;

  for (let index = 0; index < bubbleCount; index += 1) {
    const bubble = document.createElement('span');
    const duration = 19 + Math.random() * 15;

    bubble.className = 'bubble';
    bubble.style.setProperty('--bubble-left', `${Math.random() * 100}%`);
    bubble.style.setProperty('--bubble-size', `${16 + Math.random() * 38}px`);
    bubble.style.setProperty('--bubble-duration', `${duration}s`);
    bubble.style.setProperty('--bubble-delay', `${-Math.random() * duration}s`);
    bubble.style.setProperty('--bubble-sway', `${-24 + Math.random() * 48}px`);
    bubble.style.setProperty('--bubble-opacity', `${0.16 + Math.random() * 0.2}`);
    ambientEffects.append(bubble);
  }
}

const soundToggle = document.getElementById('sound-toggle');
const soundStatus = document.getElementById('sound-status');
const soundVolume = document.getElementById('sound-volume');
const soundVolumeValue = document.getElementById('sound-volume-value');
let statusTimeout;
let audioContext;
let masterGain;
let outputCompressor;
let musicGain;
let effectGain;
let masterVolume = soundVolume ? Number(soundVolume.value) / 100 : 0.8;
let soundEnabled = false;
let resumeAudioWhenVisible = false;
let musicScheduler;
let nextMusicStep = 0;
let nextMusicStepTime = 0;
let lastInteractionSoundAt = 0;
const activeVoices = new Set();
const activeEffects = new Set();
const balloonColors = ['#f5f0dc', '#cce9df', '#b9ded8', '#c8d3e8', '#f3e5b3'];
let balloonSequence = 0;
let lastBalloonLeft = 50;
const musicTempo = 96;
const musicStepDuration = 60 / musicTempo / 2;
const musicPhrase = [
  { chord: [53, 57, 60, 65], bass: 41, melody: [72, null, 76, 79, null, 76, 72, 69] },
  { chord: [50, 53, 57, 62], bass: 38, melody: [69, null, 74, 77, 76, null, 74, 69] },
  { chord: [46, 50, 53, 58], bass: 34, melody: [70, 74, null, 77, 74, null, 72, 70] },
  { chord: [48, 52, 55, 60], bass: 36, melody: [67, null, 72, 76, 79, null, 76, 72] },
  { chord: [53, 57, 60, 65], bass: 41, melody: [72, null, 76, 79, 81, null, 79, 76] },
  { chord: [50, 53, 57, 62], bass: 38, melody: [77, 76, null, 74, 69, null, 72, 74] },
  { chord: [43, 46, 50, 55], bass: 31, melody: [67, null, 70, 74, 77, 74, null, 70] },
  { chord: [48, 52, 55, 60], bass: 36, melody: [72, null, 76, 79, 76, null, 72, 67] },
];

function showSoundStatus(message) {
  if (!soundStatus) {
    return;
  }

  soundStatus.textContent = message;
  soundStatus.classList.add('is-visible');
  window.clearTimeout(statusTimeout);
  statusTimeout = window.setTimeout(() => {
    soundStatus.classList.remove('is-visible');
  }, 7000);
}

function updateSoundButton(isEnabled) {
  if (!soundToggle) {
    return;
  }

  const label = isEnabled ? 'Tắt nhạc nền và hiệu ứng âm thanh' : 'Bật nhạc nền và hiệu ứng âm thanh';
  soundToggle.classList.toggle('is-enabled', isEnabled);
  soundToggle.setAttribute('aria-pressed', String(isEnabled));
  soundToggle.setAttribute('aria-label', label);
  soundToggle.title = label;
}

function updateMasterVolume(value) {
  const parsedValue = Number(value);
  if (!Number.isFinite(parsedValue)) {
    return;
  }

  masterVolume = Math.max(0, Math.min(1, parsedValue / 100));
  if (masterGain && audioContext) {
    masterGain.gain.setTargetAtTime(masterVolume, audioContext.currentTime, 0.025);
  }

  const percent = `${Math.round(masterVolume * 100)}%`;
  if (soundVolumeValue) {
    soundVolumeValue.value = percent;
    soundVolumeValue.textContent = percent;
  }
  soundVolume?.setAttribute('aria-valuetext', percent);
}

async function initializeAudio() {
  if (!window.AudioContext) {
    throw new Error('Trình duyệt này không hỗ trợ Web Audio API.');
  }

  if (!audioContext) {
    audioContext = new AudioContext();
    masterGain = audioContext.createGain();
    outputCompressor = audioContext.createDynamicsCompressor();
    musicGain = audioContext.createGain();
    effectGain = audioContext.createGain();
    masterGain.gain.value = masterVolume;
    musicGain.gain.value = 0.94;
    effectGain.gain.value = 0.72;
    outputCompressor.threshold.value = -8;
    outputCompressor.knee.value = 8;
    outputCompressor.ratio.value = 6;
    outputCompressor.attack.value = 0.004;
    outputCompressor.release.value = 0.2;
    musicGain.connect(masterGain);
    effectGain.connect(masterGain);
    masterGain.connect(outputCompressor);
    outputCompressor.connect(audioContext.destination);
  }

  masterGain.gain.setValueAtTime(masterVolume, audioContext.currentTime);
  if (audioContext.state !== 'running') {
    await audioContext.resume();
  }
}

if (soundVolume) {
  updateMasterVolume(soundVolume.value);
  soundVolume.addEventListener('input', () => updateMasterVolume(soundVolume.value));
}

function midiFrequency(note) {
  return 440 * 2 ** ((note - 69) / 12);
}

function playVoice(frequency, startTime, duration, volume, destination, type = 'sine', effect = false) {
  if (!audioContext || !destination || activeVoices.size >= 32) {
    return;
  }

  const oscillator = audioContext.createOscillator();
  const envelope = audioContext.createGain();
  const now = Math.max(startTime, audioContext.currentTime);
  const endTime = now + duration;

  oscillator.type = type;
  oscillator.frequency.setValueAtTime(frequency, now);
  envelope.gain.setValueAtTime(0.0001, now);
  envelope.gain.exponentialRampToValueAtTime(Math.max(volume, 0.0002), now + Math.min(0.035, duration * 0.15));
  envelope.gain.exponentialRampToValueAtTime(0.0001, endTime);
  oscillator.connect(envelope);
  envelope.connect(destination);

  const voice = { oscillator, envelope, effect };
  activeVoices.add(voice);
  if (effect) {
    activeEffects.add(voice);
  }

  oscillator.addEventListener('ended', () => {
    activeVoices.delete(voice);
    activeEffects.delete(voice);
    oscillator.disconnect();
    envelope.disconnect();
  }, { once: true });

  oscillator.start(now);
  oscillator.stop(endTime + 0.025);
}

function playEffect(kind = 'click') {
  if (!soundEnabled || !audioContext || audioContext.state !== 'running' || activeEffects.size >= 6) {
    return;
  }

  const now = audioContext.currentTime;
  const patterns = {
    click: [{ note: 79, offset: 0, duration: 0.075, volume: 0.045 }],
    bubble: [{ note: 88, offset: 0, duration: 0.11, volume: 0.065, type: 'sine' }],
    balloon: [{ note: 79, offset: 0, duration: 0.13, volume: 0.05 }, { note: 84, offset: 0.07, duration: 0.2, volume: 0.045 }],
    toggle: [{ note: 72, offset: 0, duration: 0.18, volume: 0.055 }, { note: 76, offset: 0.11, duration: 0.2, volume: 0.05 }, { note: 79, offset: 0.22, duration: 0.28, volume: 0.045 }],
  };
  const pattern = patterns[kind] || patterns.click;

  pattern.forEach((tone) => {
    playVoice(midiFrequency(tone.note), now + tone.offset, tone.duration, tone.volume, effectGain, 'sine', true);
  });
}

function scheduleMusicStep() {
  const step = nextMusicStep % (musicPhrase.length * 8);
  const bar = musicPhrase[Math.floor(step / 8)];
  const beat = step % 8;
  const when = nextMusicStepTime;

  if (beat === 0) {
    bar.chord.forEach((note, index) => {
      playVoice(midiFrequency(note), when + index * 0.035, 1.7, 0.035, musicGain, 'sine');
    });
    playVoice(midiFrequency(bar.bass), when, 0.72, 0.055, musicGain, 'triangle');
  } else if (beat === 4) {
    playVoice(midiFrequency(bar.bass + 12), when, 0.58, 0.035, musicGain, 'triangle');
    playVoice(midiFrequency(bar.chord[1] + 12), when, 0.9, 0.018, musicGain, 'sine');
  }

  const melodyNote = bar.melody[beat];
  if (melodyNote !== null) {
    playVoice(midiFrequency(melodyNote), when, beat % 2 === 0 ? 0.3 : 0.23, 0.1, musicGain, 'triangle');
    playVoice(midiFrequency(melodyNote + 12), when + 0.012, 0.17, 0.018, musicGain, 'sine');
  }

  if (beat === 2 || beat === 6) {
    const pluck = bar.chord[beat === 2 ? 2 : 1] + 12;
    playVoice(midiFrequency(pluck), when, 0.16, 0.042, musicGain, 'sine');
  }

  nextMusicStep = (nextMusicStep + 1) % (musicPhrase.length * 8);
  nextMusicStepTime += musicStepDuration;
}

function scheduleMusicAhead() {
  if (!soundEnabled || audioContext?.state !== 'running') {
    return;
  }

  const totalSteps = musicPhrase.length * 8;
  if (nextMusicStepTime < audioContext.currentTime - musicStepDuration) {
    const missedSteps = Math.floor((audioContext.currentTime - nextMusicStepTime) / musicStepDuration);
    nextMusicStep = (nextMusicStep + missedSteps) % totalSteps;
    nextMusicStepTime += missedSteps * musicStepDuration;
  }

  while (nextMusicStepTime < audioContext.currentTime + 0.16) {
    scheduleMusicStep();
  }
}

function startBackgroundMusic(continuePhrase = false) {
  if (!soundEnabled || !audioContext || audioContext.state !== 'running' || musicScheduler) {
    return;
  }

  if (!continuePhrase) {
    nextMusicStep = 0;
  }
  nextMusicStepTime = audioContext.currentTime + 0.06;
  scheduleMusicAhead();
  musicScheduler = window.setInterval(scheduleMusicAhead, 50);
}

function stopAllAudio() {
  if (musicScheduler) {
    window.clearInterval(musicScheduler);
    musicScheduler = undefined;
  }

  if (!audioContext) {
    return;
  }

  const now = audioContext.currentTime;
  activeVoices.forEach(({ oscillator, envelope }) => {
    envelope.gain.cancelScheduledValues(now);
    envelope.gain.setValueAtTime(Math.max(envelope.gain.value, 0.0001), now);
    envelope.gain.exponentialRampToValueAtTime(0.0001, now + 0.018);
    try {
      oscillator.stop(now + 0.022);
    } catch (error) {
      if (!(error instanceof DOMException && error.name === 'InvalidStateError')) {
        throw error;
      }
    }
  });

  activeEffects.clear();
}

function pauseMusicScheduler() {
  if (musicScheduler) {
    window.clearInterval(musicScheduler);
    musicScheduler = undefined;
  }
}

function createFloatingBalloon() {
  if (!balloonField || reducedMotion.matches) {
    return;
  }

  const duration = 20 + Math.random() * 15;
  const maxSway = Math.min(140, window.innerWidth * 0.2);
  const balloon = document.createElement('span');
  const body = document.createElement('span');
  const string = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
  const path = document.createElementNS('http://www.w3.org/2000/svg', 'path');

  balloon.className = 'floating-balloon';
  body.className = 'floating-balloon-body';
  string.classList.add('floating-balloon-string');
  string.setAttribute('viewBox', '0 0 30 100');
  string.setAttribute('preserveAspectRatio', 'none');
  string.setAttribute('aria-hidden', 'true');
  path.setAttribute('d', 'M15 0 C2 14 28 26 15 39 S3 65 15 78 S28 91 15 100');
  string.append(path);
  balloon.append(body, string);

  const isGrouped = balloonSequence % 4 === 1;
  let left = isGrouped
    ? lastBalloonLeft + (Math.random() * 12 - 6)
    : 4 + Math.random() * 84;
  left = Math.max(3, Math.min(91, left));
  lastBalloonLeft = left;
  balloonSequence += 1;

  balloon.style.setProperty('--balloon-left', `${left}%`);
  balloon.style.setProperty('--balloon-width', `${28 + Math.random() * 22}px`);
  balloon.style.setProperty('--balloon-height', `${38 + Math.random() * 28}px`);
  balloon.style.setProperty('--string-length', `${52 + Math.random() * 38}px`);
  balloon.style.setProperty('--balloon-duration', `${duration}s`);
  balloon.style.setProperty('--balloon-delay', `${-Math.random() * duration}s`);
  balloon.style.setProperty('--balloon-sway', `${maxSway * (0.32 + Math.random() * 0.48)}px`);
  balloon.style.setProperty('--balloon-color', balloonColors[Math.floor(Math.random() * balloonColors.length)]);
  balloon.addEventListener('animationiteration', () => {
    const nextLeft = 4 + Math.random() * 84;
    const nextDuration = 20 + Math.random() * 15;
    balloon.style.setProperty('--balloon-left', `${nextLeft}%`);
    balloon.style.setProperty('--balloon-duration', `${nextDuration}s`);
    balloon.style.setProperty('--balloon-sway', `${Math.min(140, window.innerWidth * 0.2) * (0.32 + Math.random() * 0.48)}px`);
    balloon.style.setProperty('--balloon-color', balloonColors[Math.floor(Math.random() * balloonColors.length)]);
  });
  balloonField.append(balloon);
}

function popBalloon(balloon) {
  if (!balloon || balloon.classList.contains('is-popped')) {
    return;
  }

  if (soundEnabled) {
    playEffect('balloon');
  }
  balloon.classList.add('is-popped');
  window.setTimeout(() => {
    balloon.remove();
    createFloatingBalloon();
  }, 220);
}

if (balloonField && !reducedMotion.matches) {
  for (let index = 0; index < 5; index += 1) {
    createFloatingBalloon();
  }
}

if (soundToggle) {
  soundToggle.addEventListener('click', async () => {
    if (soundEnabled) {
      soundEnabled = false;
      updateSoundButton(false);
      resumeAudioWhenVisible = false;
      stopAllAudio();
      if (audioContext?.state === 'running') {
        soundToggle.disabled = true;
        try {
          await audioContext.suspend();
        } catch (error) {
          showSoundStatus(error instanceof Error ? error.message : 'Không thể tắt hiệu ứng âm thanh.');
        } finally {
          soundToggle.disabled = false;
        }
      }
      return;
    }

    soundToggle.disabled = true;
    try {
      await initializeAudio();
      soundEnabled = true;
      updateSoundButton(true);
      startBackgroundMusic();
      playEffect('toggle');
    } catch (error) {
      soundEnabled = false;
      updateSoundButton(false);
      showSoundStatus(error instanceof Error ? error.message : 'Không thể bật hiệu ứng âm thanh.');
    } finally {
      soundToggle.disabled = false;
    }
  });
}

document.addEventListener('click', (event) => {
  if (!(event.target instanceof Element)) {
    return;
  }

  const clickedContent = event.target.closest('a, button, input, textarea, select, p, h1, h2, h3, h4, li, strong, small, label, .section-label, .eyebrow, .brand');
  const balloon = event.target.closest('.floating-balloon') || (!clickedContent && [...(balloonField?.querySelectorAll('.floating-balloon') || [])].find((item) => {
    const bounds = item.getBoundingClientRect();
    return event.clientX >= bounds.left && event.clientX <= bounds.right &&
      event.clientY >= bounds.top && event.clientY <= bounds.bottom;
  }));
  if (balloon) {
    popBalloon(balloon);
    return;
  }

  if (!soundEnabled) {
    return;
  }

  const control = event.target.closest('button, a[href], [role="button"], input[type="button"], input[type="submit"]');
  if (!control || control === soundToggle) {
    return;
  }

  const now = performance.now();
  if (now - lastInteractionSoundAt < 110) {
    return;
  }
  lastInteractionSoundAt = now;

  if (control.matches('button, [role="button"], input[type="button"], input[type="submit"], .button')) {
    playEffect('click');
  } else if (control.matches('a[href="#about"]') || control.closest('#about')) {
    playEffect('balloon');
  } else if (control.matches('a[href]')) {
    playEffect('bubble');
  } else {
    playEffect('click');
  }
});

function setAnimationsPaused(paused) {
  ambientEffects?.classList.toggle('is-paused', paused);
  balloonField?.classList.toggle('is-paused', paused);
  document.querySelector('.portrait-frame')?.classList.toggle('is-paused', paused);
  soundToggle?.classList.toggle('is-paused', paused);
}

setAnimationsPaused(document.hidden);

document.addEventListener('visibilitychange', () => {
  const isHidden = document.hidden;
  setAnimationsPaused(isHidden);

  if (!isHidden && !reducedMotion.matches) {
    revealVisibleItems();
  }

  if (isHidden && soundEnabled && audioContext) {
    resumeAudioWhenVisible = true;
    pauseMusicScheduler();
    if (audioContext.state === 'running') {
      audioContext.suspend().catch((error) => {
        showSoundStatus(error instanceof Error ? error.message : 'Không thể tạm dừng hiệu ứng âm thanh.');
      });
    }
  } else if (!isHidden && soundEnabled && resumeAudioWhenVisible && audioContext) {
    resumeAudioWhenVisible = false;
    audioContext.resume()
      .then(() => startBackgroundMusic(true))
      .catch((error) => {
        soundEnabled = false;
        updateSoundButton(false);
        showSoundStatus(error instanceof Error ? error.message : 'Không thể tiếp tục hiệu ứng âm thanh.');
      });
  }
});
