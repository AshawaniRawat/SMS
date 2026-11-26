import { Navigate, Outlet } from 'react-router-dom';
import { session } from '@/auth/session';
export function PermissionRoute({ permission }:{ permission:string }) {
  if (!session.token()) return <Navigate to="/login" replace/>;
  const platformPermission=permission.startsWith('Platform.')||permission==='Audit.PlatformView';
  const correctScope=platformPermission?session.isPlatformUser():session.hasTenantContext();
  return correctScope&&session.hasPermission(permission) ? <Outlet/> : <Navigate to="/unauthorized" replace/>;
}
