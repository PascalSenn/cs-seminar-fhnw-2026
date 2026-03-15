import relay from "vite-plugin-relay";
import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [relay, react()],
  server: {
    port: 3002,
    proxy: {
      "/graphql": {
        target: process.env.GATEWAY_API_HTTP || "http://localhost:5100",
        changeOrigin: true,
      },
    },
  },
});
