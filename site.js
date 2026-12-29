// Download buttons
{
  const ready = APK.url !== "";
  for (const a of document.querySelectorAll("[data-apk]")) {
    if (ready) { a.href = APK.url; a.setAttribute("download", ""); }
    else a.textContent = a.id === "dl" ? "Download coming soon" : "How to install";
  }
  const dl = document.getElementById("dl");
  if (!ready) {
    dl.removeAttribute("href");
    dl.setAttribute("aria-disabled", "true");
    dl.style.cssText = "opacity:.6;cursor:default";
  }
  const note = ready
    ? `Version ${APK.version}, ${APK.size}. Phone testing is just starting, so tell the team if something looks wrong.`
    : "The first public version is being prepared. It will be for Android 8.0 or newer.";
  for (const p of document.querySelectorAll("[data-apk-note]")) p.textContent = note;
  document.getElementById("ver").textContent = ready ? APK.version : "Coming soon";
  document.getElementById("size").textContent = ready ? APK.size : "Coming soon";
}

// The 3D computer at the top of the page
{
  const steps = [
    ["cpu", "Install the CPU", "Match the triangle on the corner, lower it in, and close the lever."],
    ["cooler", "Attach the CPU cooler", "Set it on the CPU and plug its fan into the board."],
    ["ram", "Insert the RAM", "Match the notch, then press both ends until the clips lock."],
    ["psu", "Mount the power supply", "Slide it into the bottom of the case and fasten the screws."],
    ["board", "Mount the motherboard", "Line it up with the standoffs. Make the screws snug, not tight."],
    ["ssd", "Install the SSD", "Slide it into the small bay and fasten it."],
    ["gpu", "Install the graphics card", "Line it up with the long slot and press until it clicks."],
    ["cables", "Connect the cables", "Plug in power and data. Keep every cable away from the fans."]
  ];
  let step = 6;
  let refresh = () => {};
  const $ = id => document.getElementById(id);

  const showStep = () => {
    const done = step === steps.length;
    $("count").textContent = done ? "Finished" : `Step ${step + 1} of ${steps.length}`;
    $("stepName").textContent = done ? "Your PC is ready" : steps[step][1];
    $("stepText").textContent = done ? "The app has the full 14 steps, with checks after each one." : steps[step][2];
    $("next").textContent = done ? "Start over" : "Install";
    $("prev").disabled = step === 0;
    refresh();
  };
  $("next").addEventListener("click", () => { step = step === steps.length ? 0 : step + 1; showStep(); });
  $("prev").addEventListener("click", () => { step--; showStep(); });

  const build = () => {
    const view = $("view");
    const renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
    renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(30, 1, 0.1, 100);
    scene.add(new THREE.HemisphereLight(0xffffff, 0x5b6f96, 2.1));
    const sun = new THREE.DirectionalLight(0xffffff, 2.2);
    sun.position.set(-4, 7, 9);
    scene.add(sun);
    const root = new THREE.Group();
    scene.add(root);

    const box = (parent, size, at, color) => {
      const mesh = new THREE.Mesh(new THREE.BoxGeometry(...size), new THREE.MeshStandardMaterial({ color, roughness: 0.7 }));
      mesh.position.set(...at);
      parent.add(mesh);
      return mesh;
    };
    const fan = (parent, radius, at, hub) => {
      const g = new THREE.Group();
      g.position.set(...at);
      const disc = (r, z, color) => {
        const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r, 0.06, 32), new THREE.MeshStandardMaterial({ color, roughness: 0.7 }));
        m.rotation.x = Math.PI / 2;
        m.position.z = z;
        g.add(m);
      };
      disc(radius, 0, 0x59606b);
      for (let i = 0; i < 8; i++) {
        const blade = box(g, [radius * 0.85, radius * 0.26, 0.05], [0, 0, 0.05], 0x1b1f27);
        const a = i * Math.PI / 4;
        blade.position.set(Math.cos(a) * radius * 0.55, Math.sin(a) * radius * 0.55, 0.05);
        blade.rotation.z = a;
      }
      disc(radius * 0.32, 0.08, hub);
      parent.add(g);
    };
    // A part has a home position and an offset where it waits to be installed
    const parts = {};
    const part = (name, parent, home, wait) => {
      const g = new THREE.Group();
      g.home = new THREE.Vector3(...home);
      g.wait = g.home.clone().add(new THREE.Vector3(...wait));
      parent.add(g);
      parts[name] = g;
      return g;
    };

    // Case, open at the front
    const metal = 0x9aa5b5;
    box(root, [4.4, 4.8, 0.08], [0, 0, -0.95], 0x59647a);
    box(root, [4.4, 0.08, 1.9], [0, 2.4, 0], metal);
    box(root, [4.4, 0.08, 1.9], [0, -2.4, 0], metal);
    box(root, [0.08, 4.88, 1.9], [-2.2, 0, 0], metal);
    box(root, [0.08, 4.88, 1.9], [2.2, 0, 0], metal);
    for (const x of [-1.6, 1.6]) box(root, [0.6, 0.16, 1.5], [x, -2.52, 0], 0x1b1f27);
    for (const y of [-0.95, -1.75]) box(root, [1.2, 0.06, 1.4], [1.5, y, -0.1], 0xb9c2cf);

    const board = part("board", root, [-0.6, 0.75, -0.84], [-4.3, -0.4, 1.4]);
    box(board, [2.8, 2.9, 0.08], [0, 0, 0], 0x1f7a52);
    box(board, [0.34, 1.1, 0.4], [-1.2, 0.8, 0.22], 0xc6ccd6);
    box(board, [0.8, 0.8, 0.06], [-0.35, 0.65, 0.07], 0xe6e2d3);
    for (const x of [0.5, 0.72, 0.94, 1.16]) box(board, [0.1, 1.5, 0.08], [x, 0.6, 0.08], 0x14181f);
    for (const y of [-0.35, -0.95]) box(board, [1.9, 0.1, 0.1], [-0.25, y, 0.08], 0x14181f);
    box(board, [0.5, 0.5, 0.12], [0.95, -0.75, 0.1], 0x59606b);

    box(part("cpu", board, [-0.35, 0.65, 0.13], [0, 0, 0.9]), [0.56, 0.56, 0.08], [0, 0, 0], 0xcfd5de);
    const cooler = part("cooler", board, [-0.35, 0.65, 0.4], [0, 0, 1.6]);
    box(cooler, [1, 1, 0.4], [0, 0, 0], 0x2a2f39);
    fan(cooler, 0.46, [0, 0, 0.23], 0x3f86e8);
    const ram = part("ram", board, [0.5, 0.6, 0.3], [0, 0, 1.4]);
    for (const x of [0, 0.44]) {
      box(ram, [0.07, 1.44, 0.4], [x, 0, 0], 0x3f86e8);
      box(ram, [0.08, 1.3, 0.12], [x, 0, 0.08], 0x14181f);
    }

    const psu = part("psu", root, [-1.2, -1.72, 0], [0, 0, 3]);
    box(psu, [1.8, 1.2, 1.5], [0, 0, 0], 0x232833);
    box(psu, [1.1, 0.55, 0.03], [0, 0, 0.76], 0xf2c230);
    box(psu, [0.8, 0.08, 0.04], [0, 0.1, 0.77], 0x232833);
    box(psu, [0.8, 0.08, 0.04], [0, -0.1, 0.77], 0x232833);

    const ssd = part("ssd", root, [1.5, -0.83, 0], [0, 0, 2.8]);
    box(ssd, [0.9, 0.16, 1.1], [0, 0, 0], 0x232833);
    box(ssd, [0.7, 0.02, 0.8], [0, 0.09, 0], 0x3f86e8);

    const gpu = part("gpu", root, [-0.75, 0.4, 0], [0.5, -0.2, 2.8]);
    box(gpu, [2.5, 0.12, 1.3], [0, 0.2, 0], 0x1f7a52);
    box(gpu, [2.5, 0.36, 1.3], [0, -0.04, 0], 0x232833);
    box(gpu, [1.6, 0.1, 0.03], [0.1, -0.04, 0.66], 0xe0483f);
    box(gpu, [0.06, 0.8, 1.35], [-1.28, 0, 0], 0xd5dae2);

    const cables = part("cables", root, [0, 0, 0], [0, 0, 2]);
    const cable = (points, color, r) => {
      const curve = new THREE.CatmullRomCurve3(points.map(p => new THREE.Vector3(...p)), false, "catmullrom", 0.2);
      cables.add(new THREE.Mesh(new THREE.TubeGeometry(curve, 60, r, 10), new THREE.MeshStandardMaterial({ color, roughness: 0.6 })));
    };
    cable([[-0.35, -1.6, 0.3], [0.5, -1.5, 0.4], [1.05, -0.9, 0.1], [1.1, 0.6, -0.1], [0.72, 1, -0.7]], 0xf2c230, 0.09);
    cable([[-0.35, -1.9, 0.3], [0.5, -1.9, 0.5], [0.8, -1.2, 0.6], [1.1, -0.85, 0.5]], 0x14181f, 0.05);
    cable([[1.1, -0.83, 0.2], [0.75, -0.7, 0.3], [0.6, -0.4, -0.2], [0.35, 0, -0.75]], 0xe0483f, 0.05);
    cable([[-0.35, -1.45, 0.5], [0.3, -1.1, 0.8], [0.6, -0.2, 0.7], [0.45, 0.35, 0.4]], 0x14181f, 0.06);

    // Place every part for the current step
    const names = steps.map(s => s[0]);
    const still = matchMedia("(prefers-reduced-motion: reduce)").matches;
    let turnY = -0.5, turnX = 0.2, running = 0;
    const look = new THREE.Vector4();
    const lookGoal = new THREE.Vector4();
    const goalOf = name => {
      const waiting = name === "board" ? step <= names.indexOf("board") : names.indexOf(name) === step;
      return waiting ? parts[name].wait : parts[name].home;
    };
    const frameGoal = () => lookGoal.set(step <= 4 ? -2.1 : 0.05, 0, 0, step <= 4 ? 10.6 : 7.4);
    const draw = k => {
      let moving = false;
      for (const name of names) {
        const goal = goalOf(name);
        parts[name].position.lerp(goal, k);
        if (parts[name].position.distanceTo(goal) > 0.004) moving = true;
      }
      look.lerp(lookGoal, k);
      if (look.clone().sub(lookGoal).length() > 0.004) moving = true;
      root.rotation.set(turnX, turnY, 0);
      root.position.set(-look.x * Math.cos(turnY), 0, look.x * Math.sin(turnY));
      const half = Math.tan(THREE.MathUtils.degToRad(15));
      camera.position.z = Math.max(look.w / camera.aspect, 6.6) / (2 * half) + 1;
      renderer.render(scene, camera);
      return moving;
    };
    const loop = () => { running = draw(0.14) ? requestAnimationFrame(loop) : 0; };
    refresh = () => {
      for (const name of names) {
        const show = name === "board" || names.indexOf(name) <= step;
        if (show && !parts[name].visible) parts[name].position.copy(goalOf(name));
        parts[name].visible = show;
      }
      frameGoal();
      if (still) draw(1);
      else if (!running) running = requestAnimationFrame(loop);
    };

    view.replaceChildren(renderer.domElement);
    const fit = new ResizeObserver(() => {
      renderer.setSize(view.clientWidth, view.clientHeight);
      camera.aspect = view.clientWidth / view.clientHeight;
      camera.updateProjectionMatrix();
      draw(0);
    });
    refresh();
    draw(1);
    fit.observe(view);

    let last = null;
    view.addEventListener("pointerdown", e => { last = [e.clientX, e.clientY]; view.setPointerCapture(e.pointerId); });
    view.addEventListener("pointermove", e => {
      if (!last) return;
      turnY = THREE.MathUtils.clamp(turnY + (e.clientX - last[0]) * 0.008, -1.3, 1.1);
      turnX = THREE.MathUtils.clamp(turnX + (e.clientY - last[1]) * 0.006, -0.3, 0.8);
      last = [e.clientX, e.clientY];
      if (!running) draw(0);
    });
    for (const type of ["pointerup", "pointercancel"]) view.addEventListener(type, () => { last = null; });
  };

  showStep();
  const fallback = $("view").innerHTML;
  try { build(); } catch (err) {
    refresh = () => {};
    $("view").innerHTML = fallback;
    console.warn("3D view is not available, showing a picture instead.", err);
  }
}
