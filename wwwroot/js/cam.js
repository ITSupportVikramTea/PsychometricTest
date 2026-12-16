// Camera helper: friendly errors, real-camera preference (virtual camera skip), device picker, snapshot + brightness
window.Cam = {
  stream: null,
  VIRTUAL: /virtual|obs|manycam|droidcam|iriun|camo|snap camera|epoccam|splitcam|xsplit|imaging edge|ndi|streamlabs|vcam/i,
  stop() { if (this.stream) this.stream.getTracks().forEach(t => t.stop()); this.stream = null; },
  async start(video, id) {
    if (!window.isSecureContext || !navigator.mediaDevices || !navigator.mediaDevices.getUserMedia)
      throw new Error('Camera needs HTTPS (or http://localhost). If this page is opened via http://IP, the browser blocks the camera.');
    this.stop();
    const v = { width: { ideal: 640 }, height: { ideal: 480 } };
    if (id) v.deviceId = { exact: id }; else v.facingMode = 'user';
    let s;
    try { s = await navigator.mediaDevices.getUserMedia({ video: v, audio: false }); }
    catch (e) {
      const m = {
        NotAllowedError: 'Camera permission is blocked. Click the 🔒/camera icon in the address bar → Allow, then refresh the page.',
        NotFoundError: 'No camera found. Please connect a camera.',
        NotReadableError: 'The camera is being used by another app (Teams/Zoom/Camera). Please close it.',
        OverconstrainedError: 'This camera is not available. Please select another one.'
      };
      throw new Error(m[e.name] || ('Camera error: ' + e.name));
    }
    video.srcObject = s; video.muted = true; video.setAttribute('playsinline', '');
    await video.play();
    if (!video.videoWidth) await new Promise(r => video.addEventListener('loadedmetadata', r, { once: true }));
    this.stream = s;
    return s;
  },
  // Camera start + real camera auto-select + dropdown. cb(snapshot) pratyek vela camera badalyavar yeto.
  async open(video, sel, cb) {
    const check = () => setTimeout(() => cb && cb(this.snapshot(video)), 1200);
    let s = await this.start(video);
    const devs = (await navigator.mediaDevices.enumerateDevices()).filter(d => d.kind === 'videoinput');
    const cur = devs.find(d => d.deviceId === s.getVideoTracks()[0].getSettings().deviceId);
    if (cur && this.VIRTUAL.test(cur.label)) {
      const real = devs.find(d => !this.VIRTUAL.test(d.label));
      if (real) s = await this.start(video, real.deviceId);
    }
    const now = s.getVideoTracks()[0].getSettings().deviceId;
    if (sel) {
      sel.innerHTML = devs.map((d, i) => '<option value="' + d.deviceId + '"' + (d.deviceId === now ? ' selected' : '') + '>' + (d.label || ('Camera ' + (i + 1))) + '</option>').join('');
      sel.onchange = async () => { try { await this.start(video, sel.value); check(); } catch (e) { cb && cb(null, e.message); } };
    }
    check();
    return s;
  },
  snapshot(video, w = 320, h = 240) {
    if (!video.videoWidth) return null;
    const c = document.createElement('canvas'); c.width = w; c.height = h;
    const x = c.getContext('2d'); x.drawImage(video, 0, 0, w, h);
    const d = x.getImageData(0, 0, w, h).data; let sum = 0, n = 0;
    for (let i = 0; i < d.length; i += 16) { sum += d[i] + d[i + 1] + d[i + 2]; n += 3; }
    return { image: c.toDataURL('image/jpeg', 0.6), bright: sum / n };
  }
};
