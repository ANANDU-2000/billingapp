# Backend Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["FrozenApi.csproj", "."]
RUN dotnet restore "./FrozenApi.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "FrozenApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FrozenApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# CRITICAL: Install Arabic and multilingual fonts for PDF generation
# This fixes the "?????" Arabic text rendering issue in production
RUN apt-get update && apt-get install -y \
    fontconfig \
    fonts-liberation \
    fonts-dejavu-core \
    fonts-freefont-ttf \
    fonts-noto \
    fonts-noto-core \
    fonts-noto-ui-core \
    fonts-noto-cjk \
    fonts-noto-extra \
    fonts-noto-unhinted \
    fonts-arphic-ukai \
    fonts-arphic-uming \
    && fc-cache -f -v \
    && rm -rf /var/lib/apt/lists/*

# Verify Arabic fonts are available
RUN fc-list | grep -i "noto" || echo "WARNING: Noto fonts may not be installed correctly"

# Create necessary directories
RUN mkdir -p /app/wwwroot/uploads /app/invoices /app/Fonts

# Copy embedded Arabic font (already included from publish)
# Font file is at /app/Fonts/NotoNaskhArabic-Regular.ttf

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
# Don't override PORT - let Render set it via environment variable
# ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "FrozenApi.dll"]
