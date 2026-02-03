import { useQuery } from '@tanstack/react-query'
import { usersApi } from '@/lib/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { Users as UsersIcon, Mail, Building2, Package } from 'lucide-react'

export default function Users() {
  const { data: users, isLoading } = useQuery({
    queryKey: ['users'],
    queryFn: usersApi.getAll,
  })

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl font-bold text-navy-900">Users</h1>
        <p className="text-gray-600 mt-1">Personnel with assigned assets</p>
      </div>

      {isLoading ? (
        <div className="flex items-center justify-center h-64">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-navy-900"></div>
        </div>
      ) : users?.length === 0 ? (
        <Card>
          <CardContent className="text-center py-12">
            <UsersIcon className="h-12 w-12 mx-auto text-muted-foreground mb-4" />
            <p className="text-muted-foreground">No users found</p>
          </CardContent>
        </Card>
      ) : (
        <>
          {/* Users Grid - Cards for small screens */}
          <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3 xl:hidden">
            {users?.map((user) => (
              <Card key={user.id}>
                <CardHeader className="pb-2">
                  <CardTitle className="text-lg">{user.fullName || user.username}</CardTitle>
                  <p className="text-sm text-muted-foreground">@{user.username}</p>
                </CardHeader>
                <CardContent className="space-y-2">
                  <div className="flex items-center gap-2 text-sm">
                    <Mail className="h-4 w-4 text-muted-foreground" />
                    {user.email}
                  </div>
                  {user.department && (
                    <div className="flex items-center gap-2 text-sm">
                      <Building2 className="h-4 w-4 text-muted-foreground" />
                      {user.department}
                    </div>
                  )}
                  <div className="flex items-center gap-2 text-sm pt-2 border-t">
                    <Package className="h-4 w-4 text-muted-foreground" />
                    <span className="font-medium">{user.assignedAssetCount}</span>
                    <span className="text-muted-foreground">assigned assets</span>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>

          {/* Users Table - for larger screens */}
          <Card className="hidden xl:block">
            <CardContent className="p-0">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Name</TableHead>
                    <TableHead>Username</TableHead>
                    <TableHead>Email</TableHead>
                    <TableHead>Department</TableHead>
                    <TableHead>Assigned Assets</TableHead>
                    <TableHead>Joined</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {users?.map((user) => (
                    <TableRow key={user.id}>
                      <TableCell className="font-medium">
                        {user.fullName || '-'}
                      </TableCell>
                      <TableCell>@{user.username}</TableCell>
                      <TableCell>{user.email}</TableCell>
                      <TableCell>
                        {user.department ? (
                          <Badge variant="outline">{user.department}</Badge>
                        ) : (
                          '-'
                        )}
                      </TableCell>
                      <TableCell>
                        <Badge variant={user.assignedAssetCount > 0 ? 'default' : 'secondary'}>
                          {user.assignedAssetCount}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        {new Date(user.createdAt).toLocaleDateString()}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </CardContent>
          </Card>
        </>
      )}
    </div>
  )
}
