// Configuration for the ChatBot frontend
// Environment variable takes precedence over default config value

const config = {
  // Default API URL - can be overridden by VITE_API_URL environment variable
  API_URL: import.meta.env.VITE_API_URL || "https://backend.icyforest-8d63be1c.germanywestcentral.azurecontainerapps.io/"
};

export default config;
