# # Use lightweight Nginx
# FROM nginxinc/nginx-unprivileged:alpine3.22  AS runner

# USER nginx

# # Copy custom Nginx config
# COPY default.conf /etc/nginx/conf.d/default.conf

# # # Copy the static build output from the build stage to Nginx's default HTML serving directory
# # COPY --chown=nginx:nginx --from=builder /app/dist/*/browser /usr/share/nginx/html

# # # Copy Angular dist files (they’ll be built by ui service)
# # COPY ../ui/dist /usr/share/nginx/html

# # COPY --chown=nginx:nginx ../app/dist/*/browser /usr/share/nginx/html

# # Angular dist files will be mounted from volume (built by ui)

# EXPOSE 80

# CMD ["nginx", "-g", "daemon off;"]

# Stage 1: Build Angular
FROM node:20 AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN --mount=type=cache,target=/root/.npm npm ci
COPY . .
RUN npm run build --prod --output-path=dist

# Stage 2: Nginx
FROM nginxinc/nginx-unprivileged:alpine3.22
USER nginx
COPY nginx/default.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/*/browser /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]