const PROXY_CONFIG = [
  {
    context: [
      "/api",
      "/r"
    ],
    // --- ЗМІНИ ЦЕЙ РЯДОК ---
    target: "http://localhost:5104",

    secure: false
  }
];

module.exports = PROXY_CONFIG;
