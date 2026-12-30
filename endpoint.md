# Endpoint security

The API uses JWT bearer authentication. Role-protected endpoints check the
role claim in the token. Endpoints without an authorization requirement are
public.

| Method and endpoint | Security |
|---|---|
| `GET /health` | Public |
| `GET /error` | Public; returns a generic 500 problem response |
| `GET /` | Public; redirects to `/index.html` |
| `GET /api/users` | JWT required; `Admin` role |
| `GET /api/users/{id}` | JWT required; `User` or `Admin` role |
| `POST /api/users/register` | Public; new accounts are assigned the `User` role |
| `POST /api/users/login` | Public; issues a one-hour JWT after successful login |
| `PUT /api/users/{id}` | JWT required; `Admin` role |
| `DELETE /api/users/{id}` | JWT required; `Admin` role |
| `POST /api/tasks` | JWT required; any authenticated user |
| `GET /api/tasks/{id}` | JWT required; any authenticated user |
| `GET /reports/new-users` | JWT required; any authenticated user |
| `GET /reports/tasks` | JWT required; any authenticated user |
| `/swagger` and `/swagger/v1/swagger.json` | Publicly accessible. The Swagger bearer requirement documents authentication for API users; it does not enforce it on endpoints. |
| Static files | Publicly served from the configured web root, if present |

## Authorization notes

- `GET /api/users/{id}` permits any authenticated `User` or `Admin` to request
  any user's ID; it does not check ownership.
- Task endpoints require authentication but do not restrict access by task
  owner.
- This inventory describes the application's configured policies; it does not
  verify the behavior of a running deployment.
