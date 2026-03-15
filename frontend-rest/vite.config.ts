import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3001,
    proxy: {
      "/api": {
        target: process.env.GATEWAY_API_HTTP || "http://localhost:5100",
        changeOrigin: true,
      },
    },
  },
});
