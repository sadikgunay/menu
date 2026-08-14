import * as signalR from '@microsoft/signalr';

const SIGNALR_HUB_URL = process.env.NEXT_PUBLIC_SIGNALR_URL || 'http://localhost:5000/hubs/order';

let connection: signalR.HubConnection | null = null;

export const getSignalRConnection = () => {
  if (!connection) {
    connection = new signalR.HubConnectionBuilder()
      .withUrl(SIGNALR_HUB_URL, {
        skipNegotiation: false,
        transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling,
      })
      .withAutomaticReconnect()
      .build();
  }
  return connection;
};

export const startSignalR = async () => {
  const conn = getSignalRConnection();

  if (conn.state === signalR.HubConnectionState.Disconnected) {
    try {
      await conn.start();
      console.log('SignalR connected successfully.');
    } catch (err) {
      console.error('SignalR Connection Error:', err);
    }
  }

  // Wait if connection is currently in 'Connecting' state
  let attempts = 0;
  while (conn.state === signalR.HubConnectionState.Connecting && attempts < 25) {
    await new Promise((r) => setTimeout(r, 150));
    attempts++;
  }

  return conn;
};

export const safeInvoke = async (conn: signalR.HubConnection | null, methodName: string, ...args: any[]) => {
  if (!conn) return;

  let attempts = 0;
  while (conn.state !== signalR.HubConnectionState.Connected && attempts < 20) {
    if (conn.state === signalR.HubConnectionState.Disconnected) {
      try {
        await conn.start();
      } catch (e) {
        console.error('Error starting SignalR connection:', e);
      }
    }
    await new Promise((r) => setTimeout(r, 150));
    attempts++;
  }

  if (conn.state === signalR.HubConnectionState.Connected) {
    try {
      await conn.invoke(methodName, ...args);
    } catch (err) {
      console.error(`Error invoking ${methodName}:`, err);
    }
  } else {
    console.warn(`SignalR not connected (state: ${conn.state}), skipping invoke ${methodName}`);
  }
};
