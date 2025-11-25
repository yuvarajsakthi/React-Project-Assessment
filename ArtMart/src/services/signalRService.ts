import * as signalR from '@microsoft/signalr';
import toast from 'react-hot-toast';
import { API_CONFIG } from '../config/constants';

let connection: signalR.HubConnection | null = null;

export const connect = async (): Promise<boolean> => {
  if (connection?.state === signalR.HubConnectionState.Connected) {
    return true;
  }

  if (connection?.state === signalR.HubConnectionState.Connecting) {
    return false;
  }

  try {
    connection = new signalR.HubConnectionBuilder()
      .withUrl(API_CONFIG.SIGNALR_URL)
      .build();

    await connection.start();
    return true;
  } catch (error) {
    return false;
  }
};

export const joinAuctionGroup = async (artworkId: string): Promise<void> => {
  if (connection?.state === signalR.HubConnectionState.Connected) {
    await connection.invoke('JoinAuctionGroup', artworkId);
  }
};

export const leaveAuctionGroup = async (artworkId: string): Promise<void> => {
  if (connection?.state === signalR.HubConnectionState.Connected) {
    await connection.invoke('LeaveAuctionGroup', artworkId);
  }
};

export const onLiveBidUpdate = (callback: (update: any) => void): void => {
  connection?.on('LiveBidUpdate', callback);
};

export const onOutbid = (callback: (notification: any) => void): void => {
  connection?.on('YouWereOutbid', (notification) => {
    toast(`You were outbid on ${notification.artworkTitle}!`, { icon: '⚠️' });
    callback(notification);
  });
};

export const onTransactionInitiated = (callback: (transaction: any) => void): void => {
  connection?.on('TransactionInitiated', callback);
};

export const disconnect = async (): Promise<void> => {
  if (connection) {
    await connection.stop();
    connection = null;
  }
};

export const isConnected = (): boolean => {
  return connection?.state === signalR.HubConnectionState.Connected;
};