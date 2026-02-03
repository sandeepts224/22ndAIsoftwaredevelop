FROM node:20-alpine AS build
WORKDIR /app

COPY frontend/package*.json ./frontend/
RUN cd frontend && npm ci

COPY frontend/ ./frontend/
RUN cd frontend && npm run build

FROM node:20-alpine AS runtime
WORKDIR /app

COPY proxy/package*.json ./proxy/
RUN cd proxy && npm install --omit=dev

COPY proxy/ ./proxy/
COPY --from=build /app/frontend/dist ./frontend/dist

ENV PORT=3001
ENV BACKEND_URL=http://backend:5000
EXPOSE 3001

WORKDIR /app/proxy
CMD ["node", "server.js"]
