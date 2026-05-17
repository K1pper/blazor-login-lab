### Target Setup

host machine
  ├─ VS Code
  ├─ Docker
  └─ project folder
       ├─ .devcontainer/
       ├─ docker-compose.yml
       ├─ src/
       └─ tests/

### Set up on OpenSuse:
sudo zypper refresh
sudo zypper update
sudo zypper install docker docker-compose-switch
sudo systemctl enable docker
sudo systemctl start docker
sudo usermod -aG docker $USER
newgrp docker
test:
docker run hello-world

sudo rpm --import https://packages.microsoft.com/keys/microsoft.asc
sudo tee /etc/zypp/repos.d/vscode.repo > /dev/null <<EOF
[code]
name=Visual Studio Code
baseurl=https://packages.microsoft.com/yumrepos/vscode
enabled=1
type=rpm-md
gpgcheck=1
gpgkey=https://packages.microsoft.com/keys/microsoft.asc
EOF
sudo zypper refresh
sudo zypper install code
code --install-extension ms-dotnettools.csdevkit
code --install-extension ms-azuretools.vscode-containers
code --install-extension ms-vscode-remote.remote-containers
code --install-extension humao.rest-client

mkdir -p ~/dev/blazor-login-lab
cd ~/dev/blazor-login-lab

mkdir blazor-login-lab
cd blazor-login-lab

mkdir -p .devcontainer src tests

.devcontainer/devcontainer.json:
{
  "name": "Blazor Login Lab",
  "dockerComposeFile": "../docker-compose.yml",
  "service": "dev",
  "workspaceFolder": "/workspace",
  "customizations": {
    "vscode": {
      "extensions": [
        "ms-dotnettools.csdevkit",
        "ms-azuretools.vscode-containers",
        "humao.rest-client"
      ]
    }
  },
  "forwardPorts": [5000, 5001, 5173, 8080],
  "postCreateCommand": "dotnet --info"
}

docker-compose.yml:
services:
  dev:
    image: mcr.microsoft.com/dotnet/sdk:10.0
    container_name: blazor-login-dev
    working_dir: /workspace:Z
    volumes:
      - .:/workspace
      - nuget-cache:/root/.nuget/packages
    command: sleep infinity
    ports:
      - "5000:5000"
      - "5001:5001"
      - "5173:5173"
      - "8080:8080"

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: blazor-login-sqlserver
    profiles: ["mssql"]
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "Your_strong_password123!"
    ports:
      - "1433:1433"
    volumes:
      - sqlserver-data:/var/opt/mssql

volumes:
  nuget-cache:
  sqlserver-data:

git init
.gitignore
# Build
bin/
obj/

# User files
*.user
*.suo

# Rider / VS Code
.vscode/
.idea/

# OS
.DS_Store
Thumbs.db

# Logs
*.log

# SQLite
*.db
*.db-shm
*.db-wal

# Docker
.sqlserver/

# Secrets
.env
appsettings.Development.json

git config --global user.name "Peter Roden"
git config --global user.email "pjroden@gmail.com"
git add .
git commit -m "Initial docker development environment"
git remote add origin git@github.com:K1pper/blazor-login-lab.git
git push -u origin main

code .

## Step 1 — Create the solution structure

Inside the container at /workspace:

dotnet new sln -n BlazorLoginLab

dotnet new blazor -n Login.Blazor -o src/Login.Blazor
dotnet new webapi -n Login.Api -o src/Login.Api
dotnet new classlib -n Login.Domain -o src/Login.Domain
dotnet new classlib -n Login.Application -o src/Login.Application
dotnet new classlib -n Login.Infrastructure -o src/Login.Infrastructure

## Step 2 — Add projects to solution

dotnet sln add src/Login.Blazor/Login.Blazor.csproj
dotnet sln add src/Login.Api/Login.Api.csproj
dotnet sln add src/Login.Domain/Login.Domain.csproj
dotnet sln add src/Login.Application/Login.Application.csproj
dotnet sln add src/Login.Infrastructure/Login.Infrastructure.csproj

dotnet sln list

git add .
git commit -m "Create initial solution structure"


Step 3 — Establish dependency direction

This matters enormously.

We want:

Domain
   ↑
Application
   ↑
Infrastructure
   ↑
API

Blazor talks to API over HTTP.

dotnet add src/Login.Application/Login.Application.csproj reference src/Login.Domain/Login.Domain.csproj

dotnet add src/Login.Infrastructure/Login.Infrastructure.csproj reference src/Login.Application/Login.Application.csproj
dotnet add src/Login.Infrastructure/Login.Infrastructure.csproj reference src/Login.Domain/Login.Domain.csproj

dotnet add src/Login.Api/Login.Api.csproj reference src/Login.Application/Login.Application.csproj
dotnet add src/Login.Api/Login.Api.csproj reference src/Login.Infrastructure/Login.Infrastructure.csproj

## Step 4 — Build solution
dotnet build

This should succeed cleanly.

## Step 5 — Commit checkpoint
git add .
git commit -m "Create initial solution architecture"

Given I am on the login page
When I enter a valid email and password
Then I am redirected to the logged-in page
And an access token is stored for API calls

First Deliverable:

Login Page MVP

Fields:
- Email address
- Password

Validation:
- Email is required
- Email must be valid format
- Password is required

Behaviour:
- Submit button disabled while submitting
- Show generic error on failed login: "Invalid email or password"
- On successful login, navigate to /home
- No remember-me
- No password reset
- No 2FA yet

Security:
- Do not reveal whether email exists
- Use HTTPS in real deployment
- Do not store password anywhere client-side

Once this builds successfully, we’ll:

run the Blazor app
understand component structure
understand render flow
then build the login page properly

## Run the Blazor App

browse to src/Login.Blazor
`dotnet run`
http://localhost:5086

browse to src/Login.API
`dotnet run`
http://localhost:5000/swagger




