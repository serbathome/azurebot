# ChatBot Frontend

A ChatGPT-like frontend interface built with React and Vite for the ChatBot API.

## Features

- Clean, modern ChatGPT-inspired UI
- Real-time messaging with the backend API
- Loading indicators for pending responses
- Responsive design
- Configurable backend API URL via environment variable

## Getting Started

### Prerequisites

- Node.js (v18 or higher)
- The ChatBot API backend running (default: `http://localhost:5000`)

### Installation

```bash
npm install
```

### Configuration

Create a `.env` file in the frontend directory:

```bash
cp .env.example .env
```

Edit `.env` and set the backend API URL:

```
VITE_API_URL=http://localhost:5000
```

### Running the Development Server

```bash
npm run dev
```

The application will be available at `http://localhost:5173`

### Building for Production

```bash
npm run build
```

The production build will be in the `dist` folder.

### Docker

Build the Docker image:

```bash
docker build --build-arg VITE_API_URL=http://localhost:5000 -t chatbot-frontend .
```

Run the container:

```bash
docker run -p 80:80 chatbot-frontend
```

Or with Azure Container Registry:

```bash
az acr build --registry mydemoreg --image chatbotfrontend:1 --build-arg VITE_API_URL=https://your-api-url .
```

## API Integration

The frontend connects to the ChatBot API at the URL specified in `VITE_API_URL` environment variable (default: `http://localhost:5000`)

**Request Format:**
```json
{
  "message": "Your message here"
}
```

**Response Format:**
```json
{
  "message": "Agent response here",
  "thread": ""
}
```

## Usage

1. Start the ChatBot API backend
2. Run the frontend development server
3. Open your browser to `http://localhost:5173`
4. Type your message in the input field and press Enter or click the send button
